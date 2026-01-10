using UnityEngine;

public class KillZone : MonoBehaviour
{
    private void OnTriggerEnter2D(Collider2D other)
    {
        // No borres al jugador
        if (other.CompareTag("Player")) return;

        Destroy(other.gameObject);
    }
}
