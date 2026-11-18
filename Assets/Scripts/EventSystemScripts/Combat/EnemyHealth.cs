using UnityEngine;

public sealed class EnemyHealth : MonoBehaviour
{
    [SerializeField] private int maxHp = 100;

    private int currentHp;
    private bool isDead;

    public int CurrentHp => currentHp;

    public int MaxHp => maxHp;

    public bool IsDead => isDead;

    private void Awake()
    {
        currentHp = maxHp;
    }
    private void Update()
    {

        if (Input.GetKeyDown(KeyCode.Q))
        {
            TakeDamage(10, this.gameObject);
        }
    }


    public void TakeDamage(int damage, GameObject attacker)
    {
        int finalDamage = Mathf.Max(0, damage);

        if (finalDamage == 0 || isDead)
        {
            return;
        }

        currentHp = Mathf.Max(0, currentHp - finalDamage);

        GameEventBus.Publish(new EnemyDamagedEvent(
            gameObject,
            attacker,
            finalDamage,
            currentHp,
            maxHp
        ));

        if (currentHp > 0)
        {
            return;
        }

        isDead = true;

        GameEventBus.Publish(new EnemyDiedEvent(
            gameObject,
            attacker,
            transform.position
        ));

        Destroy(gameObject);
    }
}
