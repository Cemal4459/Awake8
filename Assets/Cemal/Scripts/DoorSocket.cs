using UnityEngine;

public class DoorSocket : MonoBehaviour
{
    [Header("Ayarlar")]
    public StarColor requiredColor; 
    public SpriteRenderer doorRenderer; 
    public Sprite openDoorSprite; 
    public Sprite closedDoorSprite; 
    public GameObject starOnDoor; 

    [Header("Durum")]
    public Star insertedStar; 
    public bool isOpened => insertedStar != null;
    protected Collider2D doorCollider;

    protected virtual void Awake()
    {
        doorCollider = GetComponent<Collider2D>();
        if(starOnDoor != null) starOnDoor.SetActive(false);
        if(doorRenderer != null) doorRenderer.sprite = closedDoorSprite;
    }

    public void Interact(PlayerInventory playerInv)
    {
        if (!isOpened)
        {
            if (playerInv.HasStar() && playerInv.carriedStar.starColor == requiredColor)
            {
                PlaceStar(playerInv);
            }
        }
        else
        {
            if (!playerInv.HasStar() && insertedStar.isDarkColor == playerInv.isBlackPlayer)
            {
                RemoveStar(playerInv);
            }
            else if (insertedStar.isDarkColor != playerInv.isBlackPlayer)
            {
                Debug.Log("Bu yıldız senin karakterine ait değil, geri alamazsın!");
            }
        }
    }

    // "protected virtual" yaptık ki SpecialDoorSocket burayı genişletebilsin
    protected virtual void PlaceStar(PlayerInventory playerInv)
    {
        insertedStar = playerInv.carriedStar;
        playerInv.carriedStar = null;
        
        if(starOnDoor != null) starOnDoor.SetActive(true);
        if(doorRenderer != null) doorRenderer.sprite = openDoorSprite;
        
        if(doorCollider != null) doorCollider.isTrigger = true; 
        
        playerInv.UpdateUI(); 
    }

    protected virtual void RemoveStar(PlayerInventory playerInv)
    {
        playerInv.carriedStar = insertedStar;
        
        if(starOnDoor != null) starOnDoor.SetActive(false);
        if(doorRenderer != null) doorRenderer.sprite = closedDoorSprite;
        
        if(doorCollider != null) doorCollider.isTrigger = false;
        
        insertedStar = null;
        playerInv.UpdateUI(); 
    }
}