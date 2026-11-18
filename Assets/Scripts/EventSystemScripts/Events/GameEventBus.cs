using System;
using System.Collections.Generic;
using UnityEngine;

public static class GameEventBus
{
    private static readonly object SyncRoot = new object();

    private static readonly Dictionary<Type, List<Subscription>> Subscriptions =
        new Dictionary<Type, List<Subscription>>();

    private static long nextSubscriptionId;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    private static void ResetForPlayMode()
    {
        lock (SyncRoot)
        {
            Subscriptions.Clear();
            nextSubscriptionId = 0;
        }
    }

    public static EventBusSubscription Subscribe<TEvent>(Action<TEvent> handler)
    {
        if (handler == null)
        {
            throw new ArgumentNullException(nameof(handler));
        }

        Type eventType = typeof(TEvent);
        long subscriptionId;

        lock (SyncRoot)
        {
            subscriptionId = ++nextSubscriptionId;

            if (!Subscriptions.TryGetValue(eventType, out List<Subscription> subscriptions))
            {
                subscriptions = new List<Subscription>();
                Subscriptions.Add(eventType, subscriptions);
            }

            subscriptions.Add(new Subscription(subscriptionId, handler));
        }

        return new EventBusSubscription(eventType, subscriptionId);
    }

    public static int Unsubscribe<TEvent>(Action<TEvent> handler)
    {
        if (handler == null)
        {
            throw new ArgumentNullException(nameof(handler));
        }

        Type eventType = typeof(TEvent);

        lock (SyncRoot)
        {
            if (!Subscriptions.TryGetValue(eventType, out List<Subscription> subscriptions))
            {
                return 0;
            }

            int removedCount = subscriptions.RemoveAll(subscription => subscription.Handler.Equals(handler));

            if (subscriptions.Count == 0)
            {
                Subscriptions.Remove(eventType);
            }

            return removedCount;
        }
    }

    public static void Publish<TEvent>(TEvent eventData)
    {
        Type eventType = typeof(TEvent);
        List<Subscription> snapshot;

        lock (SyncRoot)
        {
            if (!Subscriptions.TryGetValue(eventType, out List<Subscription> subscriptions) ||
                subscriptions.Count == 0)
            {
                return;
            }

            snapshot = new List<Subscription>(subscriptions);
        }

        for (int i = 0; i < snapshot.Count; i++)
        {
            if (snapshot[i].Handler is Action<TEvent> handler)
            {
                try
                {
                    handler.Invoke(eventData);
                }
                catch (Exception exception)
                {
                    Debug.LogException(exception);
                }
            }
        }
    }

    public static void Publish<TEvent>() where TEvent : new()
    {
        Publish(new TEvent());
    }

    public static int ListenerCount<TEvent>()
    {
        Type eventType = typeof(TEvent);

        lock (SyncRoot)
        {
            return Subscriptions.TryGetValue(eventType, out List<Subscription> subscriptions)
                ? subscriptions.Count
                : 0;
        }
    }

    public static void Clear<TEvent>()
    {
        Type eventType = typeof(TEvent);

        lock (SyncRoot)
        {
            Subscriptions.Remove(eventType);
        }
    }

    public static void ClearAll()
    {
        lock (SyncRoot)
        {
            Subscriptions.Clear();
        }
    }

    internal static bool Unsubscribe(Type eventType, long subscriptionId)
    {
        if (eventType == null)
        {
            throw new ArgumentNullException(nameof(eventType));
        }

        lock (SyncRoot)
        {
            if (!Subscriptions.TryGetValue(eventType, out List<Subscription> subscriptions))
            {
                return false;
            }

            int index = subscriptions.FindIndex(subscription => subscription.Id == subscriptionId);

            if (index < 0)
            {
                return false;
            }

            subscriptions.RemoveAt(index);

            if (subscriptions.Count == 0)
            {
                Subscriptions.Remove(eventType);
            }

            return true;
        }
    }

    // 保存原始委托和唯一 id。即使同一个方法被重复订阅，也能按单次订阅精确移除。
    private sealed class Subscription
    {
        public Subscription(long id, Delegate handler)
        {
            Id = id;
            Handler = handler;
        }

        public long Id { get; }

        public Delegate Handler { get; }
    }
}
