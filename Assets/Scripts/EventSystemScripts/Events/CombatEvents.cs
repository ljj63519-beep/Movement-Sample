using UnityEngine;

// 主角受到伤害后发布的事件。
// 适合 UI 血条、受击音效、屏幕震动、受击特效等系统监听。
public readonly struct PlayerDamagedEvent
{
    public readonly GameObject Player;
    public readonly GameObject Attacker;
    public readonly int Damage;
    public readonly int CurrentHp;
    public readonly int MaxHp;

    public PlayerDamagedEvent(GameObject player, GameObject attacker, int damage, int currentHp, int maxHp)
    {
        Player = player;
        Attacker = attacker;
        Damage = damage;
        CurrentHp = currentHp;
        MaxHp = maxHp;
    }
}

// 敌人受到伤害后发布的事件。
// 适合伤害飘字、受击闪烁、命中特效等系统监听。
public readonly struct EnemyDamagedEvent
{
    public readonly GameObject Enemy;
    public readonly GameObject Attacker;
    public readonly int Damage;
    public readonly int CurrentHp;
    public readonly int MaxHp;

    public EnemyDamagedEvent(GameObject enemy, GameObject attacker, int damage, int currentHp, int maxHp)
    {
        Enemy = enemy;
        Attacker = attacker;
        Damage = damage;
        CurrentHp = currentHp;
        MaxHp = maxHp;
    }
}

// 敌人死亡后发布的事件。
// 适合掉落、经验、任务计数、死亡特效等系统监听。
public readonly struct EnemyDiedEvent
{
    public readonly GameObject Enemy;
    public readonly GameObject Killer;
    public readonly Vector3 Position;

    public EnemyDiedEvent(GameObject enemy, GameObject killer, Vector3 position)
    {
        Enemy = enemy;
        Killer = killer;
        Position = position;
    }
}
