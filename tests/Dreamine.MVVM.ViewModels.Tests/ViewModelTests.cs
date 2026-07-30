using System.Collections.Concurrent;
using Dreamine.MVVM.ViewModels;
using Xunit;

namespace Dreamine.MVVM.ViewModels.Tests;

public sealed class ViewModelTests
{
    [Fact]
    public void SetProperty_RaisesChangingThenChanged()
    {
        var model = new SampleViewModel();
        var events = new List<string>();
        model.PropertyChanging += (_, e) => events.Add($"changing:{e.PropertyName}");
        model.PropertyChanged += (_, e) => events.Add($"changed:{e.PropertyName}");

        model.Name = "Dreamine";

        Assert.Equal("Dreamine", model.Name);
        Assert.Equal(["changing:Name", "changed:Name"], events);
    }

    [Fact]
    public void SetProperty_DoesNotNotifyForEqualValue()
    {
        var model = new SampleViewModel { Name = "same" };
        var count = 0;
        model.PropertyChanged += (_, _) => count++;

        model.Name = "same";

        Assert.Equal(0, count);
    }

    [Fact]
    public void RelayCommand_ExecutesOnlyWhenAllowed()
    {
        var allowed = false;
        var executions = 0;
        var command = new RelayCommand(() => executions++, () => allowed);

        command.Execute(null);
        allowed = true;
        command.Execute(null);

        Assert.Equal(1, executions);
    }

    [Fact]
    public void RelayCommand_RejectsNullExecute()
    {
        Assert.Throws<ArgumentNullException>(() => new RelayCommand(null!));
    }

    [Fact]
    public void RelayCommand_RaisesCanExecuteChanged()
    {
        var command = new RelayCommand(() => { });
        var sender = default(object);
        command.CanExecuteChanged += (value, _) => sender = value;

        command.RaiseCanExecuteChanged();

        Assert.Same(command, sender);
    }

    [Fact]
    public void GenericRelayCommand_HandlesCompatibleAndInvalidParameters()
    {
        var received = 0;
        var command = new RelayCommand<int>(value => received = value, value => value > 0);

        Assert.False(command.CanExecute(null));
        Assert.False(command.CanExecute("1"));
        Assert.False(command.CanExecute(0));
        Assert.True(command.CanExecute(7));
        command.Execute(7);

        Assert.Equal(7, received);
    }

    [Fact]
    public void GenericRelayCommand_AllowsNullForReferenceTypes()
    {
        string? received = "initial";
        var command = new RelayCommand<string?>(value => received = value);

        Assert.True(command.CanExecute(null));
        command.Execute(null);

        Assert.Null(received);
    }

    [Fact]
    public async Task AsyncRelayCommand_PreventsReentrantExecution()
    {
        var release = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
        var started = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
        var executions = 0;
        var command = new AsyncRelayCommand(async () =>
        {
            Interlocked.Increment(ref executions);
            started.SetResult();
            await release.Task;
        });

        command.Execute(null);
        await started.Task.WaitAsync(TimeSpan.FromSeconds(2));
        Assert.False(command.CanExecute(null));
        command.Execute(null);
        release.SetResult();
        await WaitUntilAsync(() => command.CanExecute(null));

        Assert.Equal(1, executions);
    }

    [Fact]
    public async Task AsyncRelayCommand_ReportsFailuresAndRecovers()
    {
        var failure = new TaskCompletionSource<Exception>(TaskCreationOptions.RunContinuationsAsynchronously);
        var command = new AsyncRelayCommand(() => throw new InvalidOperationException("boom"));
        command.ExecutionFailed += (_, exception) => failure.SetResult(exception);

        command.Execute(null);
        var observed = await failure.Task.WaitAsync(TimeSpan.FromSeconds(2));
        await WaitUntilAsync(() => command.CanExecute(null));

        Assert.Equal("boom", observed.Message);
        Assert.Same(observed, command.LastException);
    }

    [Fact]
    public async Task RaiseCanExecuteChanged_UsesCapturedSynchronizationContext()
    {
        var context = new RecordingSynchronizationContext();
        var previous = SynchronizationContext.Current;
        try
        {
            SynchronizationContext.SetSynchronizationContext(context);
            var command = new RelayCommand(() => { });
            var raised = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
            command.CanExecuteChanged += (_, _) => raised.SetResult();

            SynchronizationContext.SetSynchronizationContext(null);
            command.RaiseCanExecuteChanged();

            await raised.Task.WaitAsync(TimeSpan.FromSeconds(2));
            Assert.Equal(1, context.PostCount);
        }
        finally
        {
            SynchronizationContext.SetSynchronizationContext(previous);
        }
    }

    private static async Task WaitUntilAsync(Func<bool> predicate)
    {
        for (var attempt = 0; attempt < 100 && !predicate(); attempt++)
        {
            await Task.Delay(10);
        }

        Assert.True(predicate());
    }

    private sealed class SampleViewModel : ViewModelBase
    {
        private string _name = "";

        public string Name
        {
            get => _name;
            set => SetProperty(ref _name, value);
        }
    }

    private sealed class RecordingSynchronizationContext : SynchronizationContext
    {
        private readonly ConcurrentQueue<SendOrPostCallback> _callbacks = new();

        public int PostCount { get; private set; }

        public override void Post(SendOrPostCallback d, object? state)
        {
            PostCount++;
            _callbacks.Enqueue(d);
            ThreadPool.QueueUserWorkItem(_ =>
            {
                if (_callbacks.TryDequeue(out var callback))
                {
                    callback(state);
                }
            });
        }
    }
}
