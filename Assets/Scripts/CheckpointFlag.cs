using UnityEngine;

public class CheckpointFlag : MonoBehaviour
{
    [SerializeField] private int checkpointIndex = 0;
    [SerializeField] private Color inactiveColor = new Color(0.5f, 0.5f, 0.5f, 0.7f);
    [SerializeField] private Color activatedColor = Color.white;

    private SpriteRenderer spriteRenderer;

    void Start()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
        if (spriteRenderer != null) spriteRenderer.color = inactiveColor;
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            PlayerRespawn respawn = other.GetComponent<PlayerRespawn>();
            if (respawn != null && respawn.TrySetCheckpoint(transform.position, checkpointIndex))
            {
                if (spriteRenderer != null) spriteRenderer.color = activatedColor;
                Debug.Log("Checkpoint " + checkpointIndex + " saved!");
            }
        }
    }
}
