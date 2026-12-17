using UnityEngine;

public class Bomb : Interactable
{
    protected override void Apply(Player player)
    {
        base.Apply(player);
        player.Health -= amount;
        Debug.Log("BOOM! Player Health: " + player.Health);
    }
}
