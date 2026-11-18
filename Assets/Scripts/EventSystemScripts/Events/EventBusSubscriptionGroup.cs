using System;
using System.Collections.Generic;

public sealed class EventBusSubscriptionGroup : IDisposable
{
    private readonly List<EventBusSubscription> subscriptions = new List<EventBusSubscription>();
    private bool isDisposed;

    public int Count => subscriptions.Count;

    public bool IsDisposed => isDisposed;

    public EventBusSubscription Add(EventBusSubscription subscription)
    {
        ThrowIfDisposed();

        if (subscription == null)
        {
            throw new ArgumentNullException(nameof(subscription));
        }

        subscriptions.Add(subscription);
        return subscription;
    }

    public EventBusSubscription Subscribe<TEvent>(Action<TEvent> handler)
    {
        return Add(GameEventBus.Subscribe(handler));
    }

    public void Clear()
    {
        for (int i = subscriptions.Count - 1; i >= 0; i--)
        {
            subscriptions[i]?.Dispose();
        }

        subscriptions.Clear();
    }

    public void Dispose()
    {
        if (isDisposed)
        {
            return;
        }

        Clear();
        isDisposed = true;
        GC.SuppressFinalize(this);
    }

    private void ThrowIfDisposed()
    {
        if (isDisposed)
        {
            throw new ObjectDisposedException(nameof(EventBusSubscriptionGroup));
        }
    }
}
