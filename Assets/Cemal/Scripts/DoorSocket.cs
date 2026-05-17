using UnityEngine;
using System.Collections.Generic;

public class DoorSocket : MonoBehaviour
{
    [Header("Ayarlar")]
    public StarColor requiredColor;

    [Tooltip("Bu kapının açılması için gereken anahtar sayısı")]
    public int requiredKeyCount = 1;

    public SpriteRenderer doorRenderer;
    public Sprite openDoorSprite;
    public Sprite closedDoorSprite;

    [Header("Kapı Üstündeki Görseller")]
    public GameObject[] starsOnDoor;

    [Header("Durum")]
    public List<Star> insertedStars = new List<Star>();
    public bool isOpened => insertedStars.Count >= requiredKeyCount;

    protected Collider2D doorCollider;

    protected virtual void Awake()
    {
        doorCollider = GetComponent<Collider2D>();

        if (doorRenderer != null)
            doorRenderer.sprite = closedDoorSprite;

        if (doorCollider != null)
            doorCollider.isTrigger = false;

        UpdateDoorVisual();
    }

    public void Interact(PlayerInventory playerInv)
    {
        if (playerInv == null) return;

        if (isOpened)
        {
            Debug.Log("Kapı zaten açıldı.");
            return;
        }

        Star star = playerInv.GetLastStar();

        if (star == null)
        {
            Debug.Log("Oyuncuda yıldız yok.");
            return;
        }

        if (star.starColor != requiredColor)
        {
            Debug.Log("Bu kapı için uygun yıldız yok.");
            return;
        }

        PlaceStar(playerInv, star);
    }

    protected virtual void PlaceStar(PlayerInventory playerInv, Star star)
    {
        insertedStars.Add(star);
        playerInv.RemoveStar(star);

        UpdateDoorVisual();

        Debug.Log("Yıldız kapıya takıldı: " + insertedStars.Count + "/" + requiredKeyCount);
    }

    protected virtual void RemoveStar(PlayerInventory playerInv)
    {
        if (insertedStars.Count == 0) return;
        if (playerInv.IsFull()) return;

        Star lastStar = insertedStars[insertedStars.Count - 1];

        insertedStars.RemoveAt(insertedStars.Count - 1);
        playerInv.AddStar(lastStar);

        UpdateDoorVisual();
    }

    protected virtual void UpdateDoorVisual()
    {
        for (int i = 0; i < starsOnDoor.Length; i++)
        {
            if (starsOnDoor[i] != null)
                starsOnDoor[i].SetActive(i < insertedStars.Count);
        }

        if (doorRenderer != null)
            doorRenderer.sprite = isOpened ? openDoorSprite : closedDoorSprite;

        if (doorCollider != null)
            doorCollider.isTrigger = isOpened;
    }
}