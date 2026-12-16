// HazardRespawn.cs
// Calls Respawn() on PlayerRespawn when the player touches spikes, sawblades, or a kill zone.
using UnityEngine;

public class HazardRespawn : MonoBehaviour
{
    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            other.GetComponent<PlayerRespawn>()?.Respawn();
        }
    }
}
    

