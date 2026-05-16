using UnityEngine;

public class FootstepPlayer : MonoBehaviour
{
    [Header("Ses Dosyaları")]
    public AudioClip grassClip; // Buraya çimen mp3'ünü sürükle
    public AudioClip stoneClip; // Buraya taş mp3'ünü sürükle

    [Header("Ayarlar")]
    public float stepInterval = 0.45f; // Adım sıklığı (Yavaşsa artır, hızlıysa düşür)
    public float volume = 0.5f;        // Ses seviyesi
    
    private AudioSource audioSource;
    private Rigidbody2D rb;
    private float stepTimer;

    void Start()
    {
        audioSource = GetComponent<AudioSource>();
        rb = GetComponent<Rigidbody2D>();
    }

    void Update()
    {
        // Karakterin yatay hızı varsa ve yerdeyse ses çıkar
        // (Not: Karakterin havadayken ses çıkarmaması için isGrounded kontrolü de eklenebilir)
        if (Mathf.Abs(rb.linearVelocity.x) > 0.1f)
        {
            stepTimer -= Time.deltaTime;
            if (stepTimer <= 0)
            {
                CheckGroundAndPlay();
                stepTimer = stepInterval;
            }
        }
    }

    void CheckGroundAndPlay()
    {
        // Ayağının altına kısa bir ışın atıyoruz
        RaycastHit2D hit = Physics2D.Raycast(transform.position, Vector2.down, 1.1f, LayerMask.GetMask("Ground"));

        if (hit.collider != null)
        {
            AudioClip clipToPlay = null;

            // Etikete göre hangi sesi çalacağımızı seçiyoruz
            if (hit.collider.CompareTag("Grass"))
            {
                clipToPlay = grassClip;
            }
            else if (hit.collider.CompareTag("Stone"))
            {
                clipToPlay = stoneClip;
            }

            // Eğer bir ses seçildiyse çal
            if (clipToPlay != null)
            {
                // Pitch'i hafif değiştirerek sesin robotik gelmesini engelliyoruz
                audioSource.pitch = Random.Range(0.85f, 1.15f);
                audioSource.PlayOneShot(clipToPlay, volume);
            }
        }
    }
}