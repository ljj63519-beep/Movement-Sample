using UnityEngine;

public sealed class BattleFeedbackSystem : MonoBehaviour
{
    private readonly EventBusSubscriptionGroup events = new EventBusSubscriptionGroup();

    private void OnEnable()
    {
        // 这个组件只关心战斗反馈，所以只订阅和反馈相关的事件。
        events.Subscribe<PlayerDamagedEvent>(OnPlayerDamaged);
        events.Subscribe<EnemyDamagedEvent>(OnEnemyDamaged);
        events.Subscribe<EnemyDiedEvent>(OnEnemyDied);
    }

    private void OnDisable()
    {
        // 组件禁用或场景卸载时取消订阅，避免无效对象继续接收事件。
        events.Clear();
    }

    private void OnPlayerDamaged(PlayerDamagedEvent evt)
    {
        Debug.Log($"主角受到 {evt.Damage} 点伤害，剩余血量：{evt.CurrentHp}/{evt.MaxHp}");
    }

    private void OnEnemyDamaged(EnemyDamagedEvent evt)
    {
        Debug.Log($"敌人 {evt.Enemy.name} 受到 {evt.Damage} 点伤害，剩余血量：{evt.CurrentHp}/{evt.MaxHp}");
    }

    private void OnEnemyDied(EnemyDiedEvent evt)
    {
        Debug.Log($"敌人 {evt.Enemy.name} 死亡，位置：{evt.Position}");
    }


}
