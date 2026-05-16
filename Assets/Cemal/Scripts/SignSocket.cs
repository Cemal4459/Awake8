using UnityEngine;

public class SignSocket : MonoBehaviour
{
    [Header("Ayarlar")]
    public StarColor requiredColor; 
    public GameObject starOnSign; 

    [Header("Hedef Engeller (Çoklu)")]
    // Buraya Inspector'dan istediğin kadar engel ekleyebilirsin
    public GlobalToggleObject[] targetHazards; 

    [Header("Durum")]
    public Star insertedStar;
    [SerializeField] private bool playerInside = false;
    private PlayerInventory currentInventory;

    private void Awake()
    {
        if (starOnSign != null) starOnSign.SetActive(false);
    }

    private void Update()
    {
        if (playerInside && Input.GetKeyDown(KeyCode.F))
        {
            Debug.Log("F tuşu algılandı, Interact çağrılıyor!");
            Interact();
        }
    }

    public void Interact()
    {
        // SENİN ÇALIŞAN GARANTİ ÇÖZÜMÜN (Dokunmadım)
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
            Debug.LogError("ANALİZ: Karakter bulundu ama PlayerInventory scriptine ulaşılamıyor!");
            return;
        }

        if (insertedStar == null)
        {
            if (currentInventory.carriedStar != null)
            {
                if (currentInventory.carriedStar.starColor == requiredColor)
                {
                    PlaceStar();
                }
            }
        }
        else
        {
            RemoveStar();
        }
    }

    private void PlaceStar()
    {
        insertedStar = currentInventory.carriedStar;
        currentInventory.carriedStar = null;
        
        if (starOnSign != null) starOnSign.SetActive(true); 

        // LİSTEDEKİ TÜM ENGELLERİ TETİKLE
        ToggleAllHazards();
        
        currentInventory.UpdateUI();
    }

    private void RemoveStar()
    {
        currentInventory.PickupStar(insertedStar);
        
        if (starOnSign != null) starOnSign.SetActive(false);

        // LİSTEDEKİ TÜM ENGELLERİ TETİKLE
        ToggleAllHazards();
        
        insertedStar = null;
        currentInventory.UpdateUI();
    }

    // Yeni eklenen fonksiyon: Listedeki her şeyi tek tek tetikler
    private void ToggleAllHazards()
    {
        if (targetHazards != null && targetHazards.Length > 0)
        {
            foreach (GlobalToggleObject hazard in targetHazards)
            {
                if (hazard != null) hazard.Toggle();
            }
        }
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            playerInside = true;
            currentInventory = other.GetComponent<PlayerInventory>();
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