using System.Windows.Input;
using Dreamine.MVVM.ViewModels;
using Xunit;

namespace Dreamine.MVVM.ViewModels.Tests;

/// <summary>Checks that commands recover from dispatch, predicate and cancellation failures.</summary>
public sealed class CommandFaultTests
{
    /// <summary>Exceptions during the async-void entry point must not escape to a UI message loop.</summary>
    [Fact]
    public void FailedExecutionPredicateIsReportedWithoutStartingOrPoisoningTheGate()
    {
        var expected = new InvalidOperationException("predicate");
        int calls = 0;
        bool fail = true;
        var command = new AsyncRelayCommand(() => { calls++; return Task.CompletedTask; },
            () => fail ? throw expected : true);
        List<Exception> errors = [];
        command.ExecutionFailed += (_, error) => errors.Add(error);
        var previous = SynchronizationContext.Current;
        var context = new FaultContext();
        SynchronizationContext.SetSynchronizationContext(context);
        try
        {
            command.Execute(null);
            Assert.Equal(0, context.PostCount);
            Assert.Equal(0, calls);
            Assert.Same(expected, Assert.Single(errors));
            Assert.Same(expected, command.LastException);
            Assert.Same(expected, Assert.Throws<InvalidOperationException>(() => command.CanExecute(null)));
            fail = false;
            command.Execute(null);
            Assert.Equal(1, calls);
            Assert.True(command.CanExecute(null));
        }
        finally { SynchronizationContext.SetSynchronizationContext(previous); }
    }

    /// <summary>A typed command must report incompatible arguments to the binding before execution.</summary>
    [Fact]
    public void GenericWithoutPredicateDisablesIncompatibleArgumentsAndKeepsDirectCallDiagnostics()
    {
        int observed = -1;
        ICommand command = new RelayCommand<int>(value => observed = value);
        Assert.False(command.CanExecute(null));
        Assert.False(command.CanExecute("7"));
        Assert.Equal("parameter", Assert.Throws<ArgumentException>(() => command.Execute("7")).ParamName);
        Assert.Equal(-1, observed);
        Assert.True(command.CanExecute(7));
        command.Execute(7);
        Assert.Equal(7, observed);
        Assert.Throws<ArgumentNullException>(() => new RelayCommand<int>(null!));
        Assert.Throws<ArgumentNullException>(() => new AsyncRelayCommand(null!));
    }

    /// <summary>Cancellation releases the slot, preserves the observed failure and allows retry.</summary>
    [Fact]
    public void CancelledTaskIsObservableEvenWithoutAnErrorListener()
    {
        using var source = new CancellationTokenSource();
        source.Cancel();
        int calls = 0;
        var command = new AsyncRelayCommand(() => calls++ == 0
            ? Task.FromCanceled(source.Token) : Task.CompletedTask);
        command.Execute(null);
        var cancelled = Assert.IsAssignableFrom<OperationCanceledException>(command.LastException);
        Assert.Equal(source.Token, cancelled.CancellationToken);
        Assert.True(command.CanExecute(null));
        command.Execute(null);
        Assert.Equal(2, calls);
    }

    /// <summary>An unavailable UI context cannot keep cancelled callbacks or block a fresh subscription.</summary>
    [Fact]
    public void FailedPostPropagatesAndDoesNotBreakSubsequentNotifications()
    {
        var context = new FaultContext { Reject = true };
        var old = SynchronizationContext.Current;
        try
        {
            SynchronizationContext.SetSynchronizationContext(context);
            var command = new RelayCommand(() => { });
            int original = 0;
            EventHandler handler = (_, _) => original++;
            command.CanExecuteChanged += handler;
            SynchronizationContext.SetSynchronizationContext(null);
            Assert.Throws<ObjectDisposedException>(command.RaiseCanExecuteChanged);
            command.CanExecuteChanged -= handler;
            command.RaiseCanExecuteChanged();
            Assert.Equal(1, context.PostCount);
            SynchronizationContext.SetSynchronizationContext(context);
            int current = 0;
            command.CanExecuteChanged += (_, _) => current++;
            command.RaiseCanExecuteChanged();
            Assert.Equal(0, original);
            Assert.Equal(1, current);
        }
        finally { SynchronizationContext.SetSynchronizationContext(old); }
    }

    private sealed class FaultContext : SynchronizationContext
    {
        internal int PostCount { get; private set; }
        internal bool Reject { get; init; }
        public override void Post(SendOrPostCallback callback, object? state)
        {
            PostCount++;
            if (Reject) throw new ObjectDisposedException(nameof(FaultContext));
        }
    }
}
