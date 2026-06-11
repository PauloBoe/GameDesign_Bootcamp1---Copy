using UnityEngine;

public class KillZone : MonoBehaviour
{
    // This function automatically runs when any object with a collider enters the zone
    private void OnTriggerEnter2D(Collider2D collision)
    {
        // Check if the object that fell has the TowerBlock component
        if (collision.TryGetComponent<TowerBlock>(out TowerBlock block))
        {
            // Destroy the block GameObject entirely
            Destroy(collision.gameObject);
        }
    }
}