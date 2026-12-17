using UnityEngine;

public class Player : MonoBehaviour
{
    [SerializeField] private float moveSpeed = 5f;
    [SerializeField] private float maxHealth = 100f;
    [SerializeField] private float attackRange = 1.5f;

    private Weapon weapon;
    private float health;
    public float Health
    {
        get { return health; }
        set
        {
            if (value < 0)
                health = 0;
            else if (value > maxHealth)
                health = maxHealth;
            else
                health = value;
        }
    }
    public bool IsAlive
    {
        get { return Health > 0; }
    }

    private void Start()
    {
        Health = maxHealth;

        weapon = new Weapon("Sword", 25);

        Debug.Log("Weapon: " + weapon.Name + " (damage: " + weapon.Damage + ")");
        Debug.Log("Player Health: " + Health);
    }

    private void Update()
    {
        if (!IsAlive)
            return;

        float horizontal = Input.GetAxis("Horizontal");
        float vertical = Input.GetAxis("Vertical");

        Vector3 movement = new Vector3(horizontal, vertical, 0f);

        transform.position += movement * moveSpeed * Time.deltaTime;

        if (Input.GetKeyDown(KeyCode.Space))
        {
            Attack();
        }
    }
    private void Attack()
    {
        Debug.Log("Attack with " + weapon.Name);

        Collider2D[] hits = Physics2D.OverlapCircleAll(transform.position, attackRange);

        foreach (Collider2D hit in hits)
        {
            Enemy enemy = hit.GetComponent<Enemy>();

            if (enemy != null)
            {
                enemy.TakeDamage(weapon.Damage);
            }
        }
    }
}

