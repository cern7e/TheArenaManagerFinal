using UnityEngine;

public class Potion : Interactable
{
    protected override void Apply(Player player)
    {
        base.Apply(player);
        player.Heal(amount);
        Debug.Log("Player healed. Health: " + player.Health);
    }

    public override string GetDescription()
    {
        return "Potion: heals " + amount + " health";
    }
}
