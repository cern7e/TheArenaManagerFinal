using UnityEngine;

public class Potion : Interactable
{
    protected override void Apply(Player player)
    {
        base.Apply(player);
        player.Health += amount;
        Debug.Log("Player healed. Health: " + player.Health);
    }
}