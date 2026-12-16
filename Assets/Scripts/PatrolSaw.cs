using UnityEngine;

public class BouncingSaw : MonoBehaviour
{
    [SerializeField] private Vector2 moveDirection = new Vector2(1f, 0f);
    [SerializeField] private float moveSpeed = 4f;
    private Rigidbody2D rb;
    private bool isStopped = false;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        moveDirection = moveDirection.normalized;
    }

    void FixedUpdate()
    {
        if (isStopped)
        {
            rb.linearVelocity = Vector2.zero;
            return;
        }
        rb.linearVelocity = moveDirection * moveSpeed;
    }

    public void StopSaw()
    {
        isStopped = true;
        if (rb != null) rb.linearVelocity = Vector2.zero;
    }

    void OnCollisionEnter2D(Collision2D collision)
    {
        if (isStopped || collision.gameObject.CompareTag("Player")) return;

        Vector2 wallNormal = collision.GetContact(0).normal;
        moveDirection = Vector2.Reflect(moveDirection, wallNormal).normalized;
        transform.position += (Vector3)(wallNormal * 0.05f);
    }
}
