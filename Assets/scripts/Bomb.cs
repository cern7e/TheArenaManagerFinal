using UnityEngine;

public class Bomb : Interactable
{
    protected override void Apply(Player player)
    {
        base.Apply(player);
        player.TakeDamage(amount);
        Debug.Log("BOOM! Player Health: " + player.Health);
    }
}
