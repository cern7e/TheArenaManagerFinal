using UnityEngine;

public class Player : MonoBehaviour, IDamageable
{
    [SerializeField] private float moveSpeed = 5f;
    [SerializeField] private float maxHealth = 100f;
    [SerializeField] private float attackRange = 1.5f;
    [SerializeField] private Color hitColor = new Color(0.6f, 0.95f, 1f);
    [SerializeField] private float flashTime = 0.15f;
    [SerializeField] private Color healColor = new Color(0.2f, 1f, 0.3f);
    [SerializeField] private float healTintStrength = 0.3f;

    private Weapon weapon;
    private Rigidbody2D rb;
    private SpriteRenderer spriteRenderer;
    private Color normalColor;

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

        rb = GetComponent<Rigidbody2D>();
        spriteRenderer = GetComponent<SpriteRenderer>();
        normalColor = spriteRenderer.color;

        Debug.Log("Weapon: " + weapon.Name + " (damage: " + weapon.Damage + ")");
        Debug.Log("Player Health: " + Health);
    }

    private void Update()
    {
        if (!IsAlive)
        {
            rb.linearVelocity = Vector2.zero;
            return;
        }

        float horizontal = Input.GetAxis("Horizontal");
        float vertical = Input.GetAxis("Vertical");

        Vector2 movement = new Vector2(horizontal, vertical);

        rb.linearVelocity = movement * moveSpeed;

        if (Input.GetKeyDown(KeyCode.Space))
        {
            Attack();
        }
    }

    public void TakeDamage(float amount)
    {
        Health -= amount;
        Flash(hitColor);
    }

    public void Heal(float amount)
    {
        Health += amount;
        Flash(Color.Lerp(normalColor, healColor, healTintStrength));
    }

    private void Flash(Color flashColor)
    {
        spriteRenderer.color = flashColor;
        CancelInvoke(nameof(ResetColor));
        Invoke(nameof(ResetColor), flashTime);
    }

    private void ResetColor()
    {
        spriteRenderer.color = normalColor;
    }

    private void Attack()
    {
        Debug.Log("Attack with " + weapon.Name);

        Collider2D[] hits = Physics2D.OverlapCircleAll(transform.position, attackRange);

        foreach (Collider2D hit in hits)
        {
            if (hit.gameObject == gameObject)
                continue;

            IDamageable target = hit.GetComponent<IDamageable>();

            if (target != null)
            {
                target.TakeDamage(weapon.Damage);
            }
        }
    }
}
