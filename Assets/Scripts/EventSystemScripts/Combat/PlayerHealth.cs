using UnityEngine;

public sealed class PlayerHealth : MonoBehaviour
{ 
    [SerializeField] private int maxHp = 100;

    private int currentHp;

    public int CurrentHp => currentHp;

    public int MaxHp => maxHp;

    private void Awake()
    {
        currentHp = maxHp;
    }

    public void TakeDamage(int damage, GameObject attacker)
    {
        int finalDamage = Mathf.Max(0, damage);

        if (finalDamage == 0 || currentHp <= 0)
        {
            return;
        }

        currentHp = Mathf.Max(0, currentHp - finalDamage);

        GameEventBus.Publish(new PlayerDamagedEvent(
            gameObject,
            attacker,
            finalDamage,
            currentHp,
            maxHp
        ));
    }
}
