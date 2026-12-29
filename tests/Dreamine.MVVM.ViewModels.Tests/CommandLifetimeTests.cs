using System.Collections.Generic;
using System.Windows.Input;
using Xunit;

namespace Dreamine.MVVM.ViewModels.Tests;

/// <summary>Verifies execution and notification lifetimes without a UI framework.</summary>
public sealed class CommandLifetimeTests
{
    /// <summary>Eligibility is evaluated at invocation time, including calls outside a UI.</summary>
    [Fact]
    public void AsyncCommandRechecksEligibility()
    {
        int calls = 0, events = 0;
        bool allowed = false;
        var command = new AsyncRelayCommand(() => { calls++; return Task.CompletedTask; }, () => allowed);
        command.CanExecuteChanged += (_, _) => events++;
        command.Execute(null);
        Assert.Equal(0, calls);
        Assert.Equal(0, events);
        allowed = true;
        command.Execute(null);
        Assert.Equal(1, calls);
        Assert.Equal(2, events);
        Assert.True(command.CanExecute(null));
    }

    /// <summary>A failing state observer cannot lock a command or silence another listener.</summary>
    [Fact]
    public void AsyncObserversDoNotBreakTheExecutionGate()
    {
        WithContext(context =>
        {
            int calls = 0, changed = 0;
            var primary = new InvalidOperationException("observer");
            var errors = new List<Exception>();
            var command = new AsyncRelayCommand(() => { calls++; return Task.CompletedTask; });
            command.CanExecuteChanged += (_, _) => throw primary;
            command.CanExecuteChanged += (_, _) => changed++;
            command.ExecutionFailed += (_, _) => throw new InvalidOperationException("secondary");
            command.ExecutionFailed += (_, ex) => errors.Add(ex);
            command.Execute(null);
            Assert.True(command.CanExecute(null));
            Assert.Equal(1, calls);
            Assert.Equal(2, changed);
            Assert.Equal(new[] { primary, primary }, errors);
            Assert.Same(primary, command.LastException);
            Assert.Empty(context.Posted);
        });
    }

    /// <summary>A failed observer must not replace the underlying asynchronous failure.</summary>
    [Fact]
    public void NotifiesAllFailureSubscribers()
    {
        WithContext(context =>
        {
            var original = new ApplicationException("service");
            var command = new AsyncRelayCommand(() => Task.FromException(original));
            Exception? reported = null;
            command.ExecutionFailed += (_, _) => throw new InvalidOperationException("listener");
            command.ExecutionFailed += (_, ex) => reported = ex;
            command.Execute(null);
            Assert.Same(original, reported);
            Assert.Same(original, command.LastException);
            Assert.True(command.CanExecute(null));
            Assert.Empty(context.Posted);
        });
    }

    /// <summary>Queued notifications must respect subsequent detachment and must not notify new listeners.</summary>
    /// <param name="typed">Use the generic parameterized command.</param>
    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void PostedNotificationOnlyReachesContinuousSubscribers(bool typed)
    {
        WithContext(context =>
        {
            ICommand command = typed ? new RelayCommand<int>(_ => { }) : new RelayCommand(() => { });
            Action notify = command is RelayCommand c ? c.RaiseCanExecuteChanged :
                ((RelayCommand<int>)command).RaiseCanExecuteChanged;
            int stale = 0, current = 0, future = 0;
            EventHandler old = (_, _) => stale++;
            command.CanExecuteChanged += old;
            command.CanExecuteChanged += (_, _) => current++;
            SynchronizationContext.SetSynchronizationContext(null);
            notify();
            SynchronizationContext.SetSynchronizationContext(context);
            command.CanExecuteChanged -= old;
            command.CanExecuteChanged += (_, _) => future++;
            var item = Assert.Single(context.Posted);
            item.Callback(item.State);
            Assert.Equal(0, stale);
            Assert.Equal(1, current);
            Assert.Equal(0, future);
            notify();
            Assert.Equal(0, stale);
            Assert.Equal(2, current);
            Assert.Equal(1, future);
        });
    }

    private static void WithContext(Action<QueueContext> action)
    {
        var old = SynchronizationContext.Current;
        var context = new QueueContext();
        SynchronizationContext.SetSynchronizationContext(context);
        try { action(context); }
        finally { SynchronizationContext.SetSynchronizationContext(old); }
    }

    private sealed class QueueContext : SynchronizationContext
    {
        internal List<(SendOrPostCallback Callback, object? State)> Posted { get; } = new();
        public override void Post(SendOrPostCallback d, object? state) => Posted.Add((d, state));
    }
}
