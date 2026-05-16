using UnityEngine;

public class FusionBallController : MonoBehaviour
{
    public float moveSpeed = 8f; // Karakterlerin hızına yakın bir değer ver
    private Rigidbody2D rb;
    private float moveInput;

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    void Update()
    {
        moveInput = Input.GetAxisRaw("Horizontal");
    }

    void FixedUpdate()
    {
        // Karakterlerdeki gibi yatay hızı doğrudan veriyoruz (İleri gitmesini sağlar)
        rb.linearVelocity = new Vector2(moveInput * moveSpeed, rb.linearVelocity.y);

        // Görsel olarak yuvarlanması için dönme hızı ekliyoruz
        if (moveInput != 0)
        {
            // Hareket yönüne göre topu döndür
            rb.angularVelocity = -moveInput * 500f; 
        }
        else
        {
            // Durduğunda dönmeyi de yavaşça bitir
            rb.angularVelocity = Mathf.Lerp(rb.angularVelocity, 0, Time.fixedDeltaTime * 5f);
        }
    }
}