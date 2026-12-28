using System;
using System.Diagnostics;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Input;

namespace Dreamine.MVVM.ViewModels
{
    /// <summary>
    /// Provides an asynchronous <see cref="ICommand"/> implementation that prevents
    /// re-entrant execution and exposes failure information.
    /// </summary>
    public sealed class AsyncRelayCommand : ICommand
    {
        private readonly Func<Task> _execute;
        private readonly Func<bool>? _canExecute;
        // Interlocked: 0 = idle, 1 = executing. Prevents concurrent entry without lock.
        private int _isExecuting;
        private volatile Exception? _lastException;

        /// <summary>
        /// Initializes a new instance of the <see cref="AsyncRelayCommand"/> class.
        /// </summary>
        /// <param name="execute">The asynchronous execute delegate.</param>
        /// <param name="canExecute">The optional can-execute delegate.</param>
        public AsyncRelayCommand(Func<Task> execute, Func<bool>? canExecute = null)
        {
            _execute = execute ?? throw new ArgumentNullException(nameof(execute));
            _canExecute = canExecute;
        }

        /// <inheritdoc />
        public event EventHandler? CanExecuteChanged;

        /// <summary>
        /// Reports action and CanExecuteChanged observer failures without interrupting other subscribers.
        /// </summary>
        public event EventHandler<Exception>? ExecutionFailed;

        /// <summary>
        /// Gets the most recent action or notification failure, or <c>null</c>.
        /// </summary>
        public Exception? LastException => _lastException;

        /// <inheritdoc />
        public bool CanExecute(object? parameter)
        {
            return Volatile.Read(ref _isExecuting) == 0 && (_canExecute?.Invoke() ?? true);
        }

        /// <inheritdoc />
        public async void Execute(object? parameter)
        {
            bool acquired = false;
            try
            {
                // Predicate failures must follow the same error channel as execution failures.
                if (!CanExecute(parameter) || Interlocked.CompareExchange(ref _isExecuting, 1, 0) != 0)
                    return;
                acquired = true;
                RaiseCanExecuteChanged();
                await _execute().ConfigureAwait(true);
            }
            catch (Exception error)
            {
                ReportFailure(error);
            }
            finally
            {
                if (acquired)
                {
                    Interlocked.Exchange(ref _isExecuting, 0);
                    RaiseCanExecuteChanged();
                }
            }
        }

        /// <summary>
        /// Raises the <see cref="CanExecuteChanged"/> event.
        /// </summary>
        public void RaiseCanExecuteChanged()
        {
            var handlers = CanExecuteChanged;
            if (handlers == null) return;
            foreach (var observer in handlers.GetInvocationList())
            {
                try { ((EventHandler)observer)(this, EventArgs.Empty); }
                catch (Exception error) { ReportFailure(error); }
            }
        }

        private void ReportFailure(Exception error)
        {
            _lastException = error;
            var handlers = ExecutionFailed;
            if (handlers == null)
            {
                Trace.TraceError("[AsyncRelayCommand] {0}", error);
                return;
            }

            foreach (var observer in handlers.GetInvocationList())
            {
                try { ((EventHandler<Exception>)observer)(this, error); }
                catch (Exception callbackError)
                {
                    Trace.TraceError("[AsyncRelayCommand] Failure observer threw: {0}", callbackError);
                }
            }
        }
    }
}
