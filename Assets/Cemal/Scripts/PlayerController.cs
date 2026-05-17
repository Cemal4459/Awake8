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

    [Header("Sprite")]
    public float spriteScale = 1.5f;

    private Rigidbody2D rb;
    private float horizontalInput;
    private bool isGrounded;
    private PlayerInventory inventory;
    private Animator animator;
    [Header("Footstep Sound")]
public AudioSource footstepSource;
public AudioClip grassWalkClip;

    private void Awake()
    {
        if (footstepSource == null)
    footstepSource = GetComponent<AudioSource>();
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
        HandleFootstepSound();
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
        isGrounded = groundCheck != null &&
                     Physics2D.OverlapCircle(groundCheck.position, groundCheckRadius, groundLayer);
    }

    private void UpdateAnimator()
    {
        if (animator == null) return;

        animator.SetFloat("Speed", Mathf.Abs(horizontalInput));
        animator.SetBool("IsGrounded", isGrounded);
        animator.SetFloat("VerticalVelocity", rb.linearVelocity.y);
    }

private void FlipSprite()
{
    Vector3 scale = transform.localScale;

    if (horizontalInput > 0)
    {
        scale.x = Mathf.Abs(scale.x);
    }
    else if (horizontalInput < 0)
    {
        scale.x = -Mathf.Abs(scale.x);
    }

    transform.localScale = scale;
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
    Debug.Log("E basıldı.");

    if (inventory == null)
    {
        Debug.LogError("PlayerInventory yok.");
        return;
    }

if (inventory.IsFull())
{
    Debug.Log("Envanter dolu.");
    return;
}

    Collider2D[] hits = Physics2D.OverlapCircleAll(transform.position, interactRange);
    Debug.Log("Yakındaki collider sayısı: " + hits.Length);

    foreach (Collider2D hit in hits)
    {
        Debug.Log("Yakında bulunan obje: " + hit.name);

        Star star = hit.GetComponent<Star>();

        if (star != null && !star.isInsertedInDoor)
        {
            Debug.Log("Star bulundu: " + star.name);
            inventory.PickupStar(star);
            return;
        }
    }

    Debug.LogWarning("Yakında Star scriptli obje bulunamadı.");
}

    private void DropStar()
    {
        if (inventory == null)
{
    Debug.LogError("PlayerInventory yok! Player objesine PlayerInventory scriptini ekle.");
    return;
}
        if (!inventory.HasStar()) return;

        float yanaBirakmaMesafesi = 0.8f;
        float asagiIndirmeMiktari = 0.6f;

        Vector3 sideOffset = (transform.localScale.x > 0 ? Vector3.right : Vector3.left) * yanaBirakmaMesafesi;
        Vector3 dropPosition = transform.position + sideOffset + (Vector3.down * asagiIndirmeMiktari);

        inventory.DropStar(dropPosition);
    }

    private void TryUseSocket()
    {
        if (inventory == null)
{
    Debug.LogError("PlayerInventory yok! Player objesine PlayerInventory scriptini ekle.");
    return;
}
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
    private void HandleFootstepSound()
{
    if (footstepSource == null || grassWalkClip == null) return;

    bool isMoving = Mathf.Abs(horizontalInput) > 0.1f;

    if (isMoving && isGrounded)
    {
        if (!footstepSource.isPlaying)
        {
            footstepSource.clip = grassWalkClip;
            footstepSource.loop = true;
            footstepSource.Play();
        }
    }
    else
    {
        if (footstepSource.isPlaying)
        {
            footstepSource.Stop();
        }
    }
}
}