using UnityEngine;
using UnityEngine.InputSystem;
public class MessyPlayer : MonoBehaviour
{
    [SerializeField] private Vector3 startPosition = new Vector3(-7f, -3f, 0f);
    [SerializeField] private float speed = 5f;
    [SerializeField] private float sprintMultiplier = 1.6f;

    public float boost = 1f;
    public int coins;
    public int health = 3;

    private Rigidbody2D rb;
    private Vector2 moveInput;
    private bool hasLoggedAllCoins = false;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    void Update()
    {
        Move();
        CheckHealth();
        CheckCoins();
    }

    private void Move()
    {
        moveInput = Vector2.zero;

        if (Keyboard.current.wKey.isPressed || Keyboard.current.upArrowKey.isPressed)
        {
            moveInput.y = 1f;
        }
        else if (Keyboard.current.sKey.isPressed || Keyboard.current.downArrowKey.isPressed)
        {
            moveInput.y = -1f;
        }

        if (Keyboard.current.aKey.isPressed || Keyboard.current.leftArrowKey.isPressed)
        {
            moveInput.x = -1f;
        }
        else if (Keyboard.current.dKey.isPressed || Keyboard.current.rightArrowKey.isPressed)
        {
            moveInput.x = 1f;
        }

        if (Keyboard.current.leftShiftKey.isPressed)
        {
            rb.linearVelocity = moveInput.normalized * speed * sprintMultiplier * boost;
        }
        else
        {
            rb.linearVelocity = moveInput.normalized * speed * boost;
        }
    }

    private void CheckHealth()
    {
        // Prevent permanent soft-locks in the bug-hunt room by returning the player to the start when health runs out
        if (health <= 0)
        {
            transform.position = startPosition;
            health = 3;
        }
    }

    private void CheckCoins()
    {
        // Notify the player only once when all 3 coins in the room have been collected
        if (coins >= 3 && !hasLoggedAllCoins)
        {
            Debug.Log("all coins!!");
            hasLoggedAllCoins = true;
        }
    }
}
