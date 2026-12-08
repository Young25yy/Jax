using System;
using System.Collections.Generic;
using UnityEngine;

public enum EventType
{
    PlayerHPChange,
    EnemyHPChange,
    PlayerDead,
    EnemyDead,
    SkillCDChange,
}

/// <summary>
/// 轻量事件总线。
/// 旧实现把 Action 和 Action&lt;T&gt; 混存在同一个 Dictionary&lt;EventType, Delegate&gt; 里，
/// 同一事件类型先后注册两种签名时 Delegate.Combine 会直接抛 ArgumentException，
/// 且 TriggerEvent 用 as 转换失败时是静默的。这里按「无参」与「带参」分开存储，
/// 类型不匹配时明确报错而不是悄悄失效。
/// </summary>
public class EventCenter
{
    private static EventCenter instance = new EventCenter();
    public static EventCenter Instance => instance;

    private readonly Dictionary<EventType, Action> simpleEvents = new Dictionary<EventType, Action>();
    private readonly Dictionary<EventType, Delegate> genericEvents = new Dictionary<EventType, Delegate>();

    public void AddListener(EventType type, Action callBack)
    {
        if (callBack == null) return;
        if (simpleEvents.TryGetValue(type, out var existing))
            simpleEvents[type] = existing + callBack;
        else
            simpleEvents.Add(type, callBack);
    }

    public void RemoveListener(EventType type, Action callBack)
    {
        if (callBack == null) return;
        if (simpleEvents.TryGetValue(type, out var existing) == false) return;

        var remain = existing - callBack;
        if (remain == null) simpleEvents.Remove(type);
        else simpleEvents[type] = remain;
    }

    public void AddListener<T>(EventType type, Action<T> callBack)
    {
        if (callBack == null) return;
        if (genericEvents.TryGetValue(type, out var existing))
            genericEvents[type] = Delegate.Combine(existing, callBack);
        else
            genericEvents.Add(type, callBack);
    }

    public void RemoveListener<T>(EventType type, Action<T> callBack)
    {
        if (callBack == null) return;
        if (genericEvents.TryGetValue(type, out var existing) == false) return;

        var remain = Delegate.Remove(existing, callBack);
        if (remain == null) genericEvents.Remove(type);
        else genericEvents[type] = remain;
    }

    public void TriggerEvent(EventType type)
    {
        if (simpleEvents.TryGetValue(type, out var callBack))
        {
            callBack.Invoke();
            return;
        }

        if (genericEvents.ContainsKey(type))
            Debug.LogError($"[Event] '{type}' 注册的是带参监听，不能用无参 TriggerEvent 派发");
    }

    public void TriggerEvent<T>(EventType type, T data)
    {
        if (genericEvents.TryGetValue(type, out var callBack) == false)
        {
            if (simpleEvents.ContainsKey(type))
                Debug.LogError($"[Event] '{type}' 注册的是无参监听，不能用带参 TriggerEvent 派发");
            return;
        }

        if (callBack is Action<T> action)
            action.Invoke(data);
        else
            Debug.LogError($"[Event] '{type}' 的监听签名不是 Action<{typeof(T).Name}>，派发失败（{callBack.GetType().Name}）");
    }
}
