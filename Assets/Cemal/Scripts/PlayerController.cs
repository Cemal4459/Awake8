using UnityEngine;

public class PlayerController : MonoBehaviour
{
    [Header("Movement")]
    public float moveSpeed = 6f;
    public float jumpForce = 11f;

    [Header("Ground Check")]
    public Transform groundCheck;
    public float groundCheckRadius = 0.15f;
    public LayerMask groundLayer;

    [Header("Controls")]
    public bool useWASD = true;
    public float interactRange = 1f;

    private Rigidbody2D rb;
    private float horizontalInput;
    private bool isGrounded;
    private PlayerInventory inventory;
    private Animator animator;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        inventory = GetComponent<PlayerInventory>();
        animator = GetComponent<Animator>();
    }

    private void Update()
    {
        ReadInput();
        CheckGround();
        UpdateAnimator();
        FlipSprite();

        if (JumpPressed() && isGrounded)
        {
            Jump();
        }

        HandleInteraction();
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

    private bool JumpPressed()
    {
        return useWASD ? Input.GetKeyDown(KeyCode.W) : Input.GetKeyDown(KeyCode.UpArrow);
    }

    private void Jump()
    {
        rb.linearVelocity = new Vector2(rb.linearVelocity.x, jumpForce);
    }

    private void CheckGround()
    {
        isGrounded = groundCheck != null && Physics2D.OverlapCircle(groundCheck.position, groundCheckRadius, groundLayer);
    }

    private void HandleInteraction()
    {
        KeyCode pickupKey = useWASD ? KeyCode.E : KeyCode.Keypad1;
        KeyCode dropKey = useWASD ? KeyCode.Q : KeyCode.Keypad2;
        KeyCode useKey = useWASD ? KeyCode.F : KeyCode.Keypad3;

        if (Input.GetKeyDown(pickupKey)) TryPickupStar();
        if (Input.GetKeyDown(dropKey)) DropStar();
        if (Input.GetKeyDown(useKey)) TryUseSocket();
    }

    private void TryPickupStar()
    {
        if (inventory.HasStar()) return;

        Collider2D[] hits = Physics2D.OverlapCircleAll(transform.position, interactRange);
        foreach (Collider2D hit in hits)
        {
            Star star = hit.GetComponent<Star>();
            if (star != null && !star.isInsertedInDoor)
            {
                // Envanter içindeki isDarkColor kuralına göre toplar
                inventory.PickupStar(star);
                break;
            }
        }
    }

private void DropStar()
    {
        if (!inventory.HasStar()) return;

        // Ayar Değişkenleri
        float yanaBırakmaMesafesi = 0.8f; // Karakterin ne kadar önüne düşsün?
        float asagiIndirmeMiktari = 0.6f; // Karakterin merkezinden ne kadar aşağı düşsün? (Ayak hizası için)

        // Karakterin baktığı yöne göre sağa veya sola ofset ver
        Vector3 sideOffset = (transform.localScale.x > 0 ? Vector3.right : Vector3.left) * yanaBırakmaMesafesi;
        
        // Yıldızı karakterin merkezinden biraz aşağıya ve biraz önüne konumlandır
        Vector3 dropPosition = transform.position + sideOffset + (Vector3.down * asagiIndirmeMiktari);
        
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

    private void FlipSprite()
    {
        if (horizontalInput > 0) transform.localScale = new Vector3(1.5f, 1.5f, 1f);
        else if (horizontalInput < 0) transform.localScale = new Vector3(-1.5f, 1.5f, 1f);
    }

    private void UpdateAnimator()
    {
        if (animator == null) return;
        animator.SetFloat("Speed", Mathf.Abs(horizontalInput));
        animator.SetBool("IsGrounded", isGrounded);
    }
}