using UnityEngine;

public class SignSocket : MonoBehaviour
{
    [Header("Ayarlar")]
    public StarColor requiredColor;
    public GameObject starOnSign;

    [Header("Hedef Engeller (Çoklu)")]
    public GlobalToggleObject[] targetHazards;

    [Header("Durum")]
    public Star insertedStar;

    [SerializeField] private bool playerInside = false;
    private PlayerInventory currentInventory;

    private void Awake()
    {
        if (starOnSign != null)
            starOnSign.SetActive(false);
    }

    private void Update()
    {
        if (playerInside && Input.GetKeyDown(KeyCode.F))
        {
            Debug.Log("F tuşu algılandı, SignSocket Interact çağrılıyor!");
            Interact();
        }
    }

    public void Interact()
    {
        if (currentInventory == null)
        {
            Collider2D[] hitColliders = Physics2D.OverlapCircleAll(transform.position, 2f);

            foreach (var hit in hitColliders)
            {
                if (hit.CompareTag("Player"))
                {
                    currentInventory = hit.GetComponent<PlayerInventory>();
                    break;
                }
            }
        }

        if (currentInventory == null)
        {
            Debug.LogError("Karakter bulundu ama PlayerInventory scriptine ulaşılamıyor!");
            return;
        }

        if (insertedStar == null)
        {
            Star star = currentInventory.GetLastStar();

            if (star == null)
            {
                Debug.Log("Oyuncuda takılacak yıldız yok.");
                return;
            }

            if (star.starColor != requiredColor)
            {
                Debug.Log("Bu tabelaya yanlış renkte yıldız takılamaz.");
                return;
            }

            PlaceStar(star);
        }
        else
        {
            RemoveStar();
        }
    }

    private void PlaceStar(Star star)
    {
        insertedStar = star;

        currentInventory.RemoveStar(star);

        if (starOnSign != null)
            starOnSign.SetActive(true);

        ToggleAllHazards();

        currentInventory.UpdateUI();

        Debug.Log("Tabelaya yıldız takıldı: " + star.name);
    }

    private void RemoveStar()
    {
        if (insertedStar == null)
            return;

        if (currentInventory.IsFull())
        {
            Debug.Log("Envanter dolu, tabeladaki yıldız geri alınamaz!");
            return;
        }

        currentInventory.AddStar(insertedStar);

        if (starOnSign != null)
            starOnSign.SetActive(false);

        ToggleAllHazards();

        Debug.Log("Tabeladaki yıldız geri alındı: " + insertedStar.name);

        insertedStar = null;

        currentInventory.UpdateUI();
    }

    private void ToggleAllHazards()
    {
        if (targetHazards == null || targetHazards.Length == 0)
            return;

        foreach (GlobalToggleObject hazard in targetHazards)
        {
            if (hazard != null)
                hazard.Toggle();
        }
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            playerInside = true;
            currentInventory = other.GetComponent<PlayerInventory>();

            if (currentInventory == null)
                Debug.LogError("Player objesinde PlayerInventory yok!");
        }
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            playerInside = false;
            currentInventory = null;
        }
    }
}