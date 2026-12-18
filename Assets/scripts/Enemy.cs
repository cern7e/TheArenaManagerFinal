using UnityEngine;

public class Enemy : Interactable, IDamageable
{
    [SerializeField] private float maxHealth = 50f;

    private float health;
    public float Health
    {
        get { return health; }
        private set
        {
            if (value < 0)
                health = 0;
            else if (value > maxHealth)
                health = maxHealth;
            else
                health = value;
        }
    }
    public bool IsDead
    {
        get { return Health <= 0; }
    }
    private void Start()
    {
        Health = maxHealth;
    }

    public void TakeDamage(float amount)
    {
        Health -= amount;

        Debug.Log(gameObject.name + " Health: " + Health);

        if (IsDead)
        {
            Debug.Log(gameObject.name + " is defeated!");
            Destroy(gameObject);
        }
    }

    protected override void Apply(Player player)
    {
        base.Apply(player);
        player.TakeDamage(amount);
        Debug.Log("Player hit. Health: " + player.Health);
    }

    public override string GetDescription()
    {
        return "Enemy: deals " + amount + " damage on touch";
    }
}
