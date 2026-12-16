using UnityEngine;

public class PlayerRespawn : MonoBehaviour
{
    [SerializeField] private Transform startPoint;
    [SerializeField] private float shieldDuration = 1.5f;

    private int highestCheckpointIndex = -1;
    private float shieldEndTime = 0f;
    private Rigidbody2D rb;
    private PlayerHealth playerHealth;

    public bool IsShielded => Time.time < shieldEndTime;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        playerHealth = GetComponent<PlayerHealth>();

        Vector3 initialPos = startPoint != null ? startPoint.position : transform.position;
        if (GameManager.Instance != null)
        {
            GameManager.Instance.SetRespawnPoint(initialPos);
        }
    }

    public bool TrySetCheckpoint(Vector3 flagPosition, int checkpointIndex)
    {
        if (checkpointIndex > highestCheckpointIndex)
        {
            highestCheckpointIndex = checkpointIndex;
            if (GameManager.Instance != null)
            {
                GameManager.Instance.SetRespawnPoint(flagPosition);
            }
            return true;
        }
        return false;
    }

public void Respawn()
    {
        if (IsShielded || GameManager.Instance == null || GameManager.Instance.IsGameOver) return;

        Vector3 targetPos = GameManager.Instance.RespawnPosition;
        if (rb != null)
        {
            rb.linearVelocity = Vector2.zero;
            rb.position = targetPos;
        }
        transform.position = targetPos;

        // Deal damage FIRST, then activate the 1.5s shield so the shield doesn't block this hit!
        if (playerHealth != null)
        {
            playerHealth.TakeDamage(1);
        }

        shieldEndTime = Time.time + shieldDuration;
    }
        void Update()
    {
        SpriteRenderer[] renderers = GetComponentsInChildren<SpriteRenderer>();
        float alpha = IsShielded ? (Mathf.PingPong(Time.time * 10f, 1f) > 0.5f ? 0.3f : 1f) : 1f;

        foreach (SpriteRenderer sr in renderers)
        {
            Color c = sr.color;
            c.a = alpha;
            sr.color = c;
        }
    }
}
