using UnityEngine;

public class GlobalButton : MonoBehaviour
{
    [Header("Hedef Objeler")]
    // Buraya istediğin kadar GlobalToggleObject (engel) sürükleyebilirsin
    public GlobalToggleObject[] targetObjects; 

    [Header("Görseller")]
    public Sprite idleSprite;    // Butonun normal hali
    public Sprite pressedSprite; // Butonun basılmış hali

    private bool playerInside = false;
    private bool isPressed = false;
    private SpriteRenderer sr;

    private void Awake()
    {
        sr = GetComponent<SpriteRenderer>();
        UpdateVisual();
    }

    private void Update()
    {
        // Oyuncu butonun içinde değilse tuş okuma
        if (!playerInside) return;

        // F tuşuna basıldığında (PlayerController ile uyumlu tuş)
        if (Input.GetKeyDown(KeyCode.F))
        {
            ToggleButton();
        }
    }

    private void ToggleButton()
    {
        // Durumu tersine çevir (Açıksa kapat, kapalıysa aç)
        isPressed = !isPressed;

        // Tüm hedef engelleri tetikle
        if (targetObjects != null && targetObjects.Length > 0)
        {
            foreach (GlobalToggleObject obj in targetObjects)
            {
                if (obj != null)
                {
                    obj.Toggle();
                }
            }
        }

        UpdateVisual();
        
        // Konsolda hangi butonun basıldığını görmek için (Opsiyonel)
        Debug.Log(gameObject.name + " butonuna basıldı. Yeni durum: " + isPressed);
    }

    private void UpdateVisual()
    {
        if (sr == null) return;
        sr.sprite = isPressed ? pressedSprite : idleSprite;
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        // Sadece "Player" tag'ine sahip objeler tetikleyebilir
        if (other.CompareTag("Player"))
        {
            playerInside = true;
        }
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            playerInside = false;
        }
    }
}