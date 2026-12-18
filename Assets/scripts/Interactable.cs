using UnityEngine;

public abstract class Interactable : MonoBehaviour
{
    [SerializeField] protected float amount = 10f;
    [SerializeField] protected bool destroyOnTouch = false;
    private void OnTriggerEnter2D(Collider2D other)
    {
        Player player = other.GetComponent<Player>();

        if (player != null)
        {
            Apply(player);

            if (destroyOnTouch)
            {
                Destroy(gameObject);
            }
        }
    }

    protected virtual void Apply(Player player)
    {
        Debug.Log(gameObject.name + " touched the player -> " + GetDescription());
    }

    public virtual void Describe()
    {
        Debug.Log(gameObject.name + ": " + GetDescription());
    }

    public abstract string GetDescription();
}