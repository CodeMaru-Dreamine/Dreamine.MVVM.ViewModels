using System;
using System.Collections.Generic;
using System.Threading;

namespace Dreamine.MVVM.ViewModels
{
    /// <summary>
    /// Delivers a queued notification only to subscriptions still active on the UI thread.
    /// Removing a listener releases it from outstanding posts before the UI queue drains.
    /// </summary>
    internal sealed class CanExecuteNotifications
    {
        private readonly SynchronizationContext? _context = SynchronizationContext.Current;
        private readonly object _gate = new object();
        private EventHandler? _current;
        private HashSet<PendingChange>? _pending;

        internal void Add(EventHandler? handler)
        {
            lock (_gate) _current += handler;
        }

        internal void Remove(EventHandler? handler)
        {
            lock (_gate)
            {
                _current -= handler;
                if (_pending == null) return;
                foreach (var item in _pending)
                    item.Handlers -= handler;
            }
        }

        internal void Raise(object sender)
        {
            EventHandler? handlers;
            PendingChange? item = null;
            lock (_gate)
            {
                handlers = _current;
                if (handlers == null) return;
                if (_context != null && !ReferenceEquals(SynchronizationContext.Current, _context))
                {
                    item = new PendingChange { Handlers = handlers };
                    (_pending ??= new HashSet<PendingChange>()).Add(item);
                }
            }

            if (item == null)
            {
                handlers(sender, EventArgs.Empty);
                return;
            }

            try
            {
                _context!.Post(_ => Take(item)?.Invoke(sender, EventArgs.Empty), null);
            }
            catch
            {
                Take(item);
                throw;
            }
        }

        private EventHandler? Take(PendingChange item)
        {
            lock (_gate)
            {
                _pending!.Remove(item);
                var handlers = item.Handlers;
                item.Handlers = null;
                return handlers;
            }
        }

        private sealed class PendingChange
        {
            internal EventHandler? Handlers;
        }
    }
}
