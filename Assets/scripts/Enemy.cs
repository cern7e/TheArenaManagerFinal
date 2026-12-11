using UnityEngine;

public class Enemy : MonoBehaviour
{
    [SerializeField] private float damage = 10f;

    private void OnTriggerEnter2D(Collider2D other)
    {
        Player player = other.GetComponent<Player>();

        if (player != null)
        {
            player.Health -= damage;

            Debug.Log("Player Health: " + player.Health);
        }
    }
}

