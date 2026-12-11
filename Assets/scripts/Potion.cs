using UnityEngine;

public class Potion : MonoBehaviour
{
    [SerializeField] private float healAmount = 20f;

    private void OnTriggerEnter2D(Collider2D other)
    {
        Player player = other.GetComponent<Player>();

        if (player != null)
        {
            player.Health += healAmount;

            Debug.Log("Player Health: " + player.Health);

            Destroy(gameObject);
        }
    }
}
