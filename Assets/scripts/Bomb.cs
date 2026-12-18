using UnityEngine;

public class Bomb : Interactable
{
    protected override void Apply(Player player)
    {
        base.Apply(player);
        player.TakeDamage(amount);
        Debug.Log("BOOM! Player Health: " + player.Health);
    }

    public override void Describe()
    {
        base.Describe();
        Debug.Log("   DANGER! Stay away from " + gameObject.name);
    }

    public override string GetDescription()
    {
        return "Bomb: explodes for " + amount + " damage";
    }
}
