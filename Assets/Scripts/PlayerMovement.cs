using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerMovement : MonoBehaviour
{
    [SerializeField] private float walkSpeed = 5f;
    [SerializeField] private float sprintSpeed = 9f;
     [SerializeField] private float dashDuration = 0.2f;
      [SerializeField] private float dashCooldown = 1f;
    private Rigidbody2D body;
    private SpriteRenderer SpriteRenderer;

    private bool canMove = true;

    private float dashTimer = 0f;
    private float cooldownTimer = 0f;
    

    void Start()
    {
        body = GetComponent<Rigidbody2D>();
        SpriteRenderer = GetComponent<SpriteRenderer>();
    }

    void Update()
    {
         if (!canMove)
        {
            body.linearVelocity = Vector2.zero;
            return;
        }

        Keyboard keyboard = Keyboard.current;
        if (keyboard == null) return;

        if(dashTimer > 0f) dashTimer -= Time.deltaTime;
        if (cooldownTimer > 0f) cooldownTimer -= Time.deltaTime;

        Vector2 direction = Vector2.zero;

       

        
        if (keyboard.wKey.isPressed || keyboard.upArrowKey.isPressed)
        {
            direction.y = 1;
        }
        else if (keyboard.sKey.isPressed || keyboard.downArrowKey.isPressed)
        {
            direction.y = -1;
        }

        if (keyboard.aKey.isPressed || keyboard.leftArrowKey.isPressed)
        {
            direction.x = -1;
        }
        else if (keyboard.dKey.isPressed || keyboard.rightArrowKey.isPressed)
        {
            direction.x = 1;
        }

        if (direction.x < 0)
        {
            SpriteRenderer.flipX = true;
        }
        else if (direction.x > 0)
        {
            SpriteRenderer.flipX = false;
        }

        direction = direction.normalized;

    
        float speed = walkSpeed;
        if(keyboard.leftShiftKey.isPressed)
        {
            speed = sprintSpeed;
        }

        if (keyboard.spaceKey.wasPressedThisFrame && cooldownTimer <= 0f)
        {
            dashTimer = dashDuration;
            cooldownTimer = dashCooldown;
        }

        if (dashTimer > 0f)
        {
            speed *= 3f;
        }
        body.linearVelocity = direction * speed;
    }
        public void Freeze ()
        {
            canMove = false;
            body.linearVelocity = Vector2.zero;
        }
    }
