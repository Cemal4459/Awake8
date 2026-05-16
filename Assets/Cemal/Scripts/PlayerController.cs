using UnityEngine;

public class PlayerController : MonoBehaviour
{
    [Header("Movement")]
    [SerializeField] private float moveSpeed = 6f;
    [SerializeField] private float jumpForce = 11f;

    [Header("Ground Check")]
    [SerializeField] private Transform groundCheck;
    [SerializeField] private float groundCheckRadius = 0.15f;
    [SerializeField] private LayerMask groundLayer;

    [Header("Controls")]
    [SerializeField] private bool useWASD = true;
    [SerializeField] private float interactRange = 1f;

    private Rigidbody2D rb;
    private Animator animator;
    private PlayerInventory inventory;
    private float horizontalInput;
    private bool isGrounded;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        animator = GetComponent<Animator>();
        inventory = GetComponent<PlayerInventory>();
    }

    private void Update()
    {
        ReadInput();
        CheckGround();
        HandleJump();
        HandleInteractionInput();
        FlipSprite();
        UpdateAnimator();
    }

    private void FixedUpdate()
    {
        rb.linearVelocity = new Vector2(horizontalInput * moveSpeed, rb.linearVelocity.y);
    }

    private void ReadInput()
    {
        horizontalInput = 0f;

        if (useWASD)
        {
            if (Input.GetKey(KeyCode.A)) horizontalInput = -1f;
            if (Input.GetKey(KeyCode.D)) horizontalInput = 1f;
        }
        else
        {
            if (Input.GetKey(KeyCode.LeftArrow)) horizontalInput = -1f;
            if (Input.GetKey(KeyCode.RightArrow)) horizontalInput = 1f;
        }
    }

    private void HandleJump()
    {
        if (JumpPressed() && isGrounded)
        {
            rb.linearVelocity = new Vector2(rb.linearVelocity.x, jumpForce);
        }
    }

    private bool JumpPressed()
    {
        return useWASD ? Input.GetKeyDown(KeyCode.W) : Input.GetKeyDown(KeyCode.UpArrow);
    }

    private void HandleInteractionInput()
    {
        if (inventory == null)
        {
            return;
        }

        KeyCode pickupKey = useWASD ? KeyCode.E : KeyCode.Keypad1;
        KeyCode dropKey = useWASD ? KeyCode.Q : KeyCode.Keypad2;
        KeyCode useKey = useWASD ? KeyCode.F : KeyCode.Keypad3;

        if (Input.GetKeyDown(pickupKey))
        {
            TryPickupStar();
        }

        if (Input.GetKeyDown(dropKey))
        {
            DropStar();
        }

        if (Input.GetKeyDown(useKey))
        {
            TryUseSocket();
        }
    }

    private void TryPickupStar()
    {
        if (inventory.HasStar())
        {
            return;
        }

        Collider2D[] hits = Physics2D.OverlapCircleAll(transform.position, interactRange);

        foreach (Collider2D hit in hits)
        {
            Star star = hit.GetComponent<Star>();
            if (star != null && !star.isInsertedInDoor)
            {
                inventory.PickupStar(star);
                break;
            }
        }
    }

    private void DropStar()
    {
        if (!inventory.HasStar())
        {
            return;
        }

        float dropDistance = 0.8f;
        float dropHeightOffset = 0.6f;
        Vector3 sideOffset = (transform.localScale.x > 0f ? Vector3.right : Vector3.left) * dropDistance;
        Vector3 dropPosition = transform.position + sideOffset + (Vector3.down * dropHeightOffset);

        inventory.DropStar(dropPosition);
    }

    private void TryUseSocket()
    {
        Collider2D[] hits = Physics2D.OverlapCircleAll(transform.position, interactRange);

        foreach (Collider2D hit in hits)
        {
            DoorSocket socket = hit.GetComponent<DoorSocket>();
            if (socket != null)
            {
                socket.Interact(inventory);
                break;
            }
        }
    }

    private void CheckGround()
    {
        isGrounded = groundCheck != null &&
                     Physics2D.OverlapCircle(groundCheck.position, groundCheckRadius, groundLayer);
    }

    private void FlipSprite()
    {
        Vector3 scale = transform.localScale;

        if (horizontalInput > 0f)
        {
            scale.x = Mathf.Abs(scale.x);
        }
        else if (horizontalInput < 0f)
        {
            scale.x = -Mathf.Abs(scale.x);
        }

        transform.localScale = scale;
    }

    private void UpdateAnimator()
    {
        if (animator == null)
        {
            return;
        }

        animator.SetFloat("Speed", Mathf.Abs(horizontalInput));
        animator.SetBool("IsGrounded", isGrounded);
        animator.SetFloat("VerticalVelocity", rb.linearVelocity.y);
    }
}
