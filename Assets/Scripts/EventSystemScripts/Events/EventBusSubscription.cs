using System;

public sealed class EventBusSubscription : IDisposable
{
    private readonly Type eventType;
    private readonly long subscriptionId;
    private bool isDisposed;

    internal EventBusSubscription(Type eventType, long subscriptionId)
    {
        this.eventType = eventType ?? throw new ArgumentNullException(nameof(eventType));
        this.subscriptionId = subscriptionId;
    }

    public Type EventType => eventType;

    public bool IsDisposed => isDisposed;

    public void Dispose()
    {
        if (isDisposed)
        {
            return;
        }

        isDisposed = true;
        GameEventBus.Unsubscribe(eventType, subscriptionId);
        GC.SuppressFinalize(this);
    }
}
