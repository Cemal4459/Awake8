using UnityEngine;
using UnityEngine.UI;
using System.Collections.Generic;

public class PlayerInventory : MonoBehaviour
{
    [Header("Inventory")]
    public List<Star> carriedStars = new List<Star>();
    public int maxCarryCount = 3;

    public bool isBlackPlayer;

    [Header("UI")]
    public Image slotIcon;

    public bool HasStar()
    {
        return carriedStars.Count > 0;
    }

    public bool IsFull()
    {
        return carriedStars.Count >= maxCarryCount;
    }

    public Star GetLastStar()
    {
        if (carriedStars.Count == 0)
            return null;

        return carriedStars[carriedStars.Count - 1];
    }

    public void RemoveStar(Star star)
    {
        if (star == null) return;

        carriedStars.Remove(star);
        UpdateUI();
    }

    public void AddStar(Star star)
    {
        if (star == null) return;

        if (IsFull())
        {
            Debug.Log("Envanter dolu, yıldız geri eklenemedi!");
            return;
        }

        carriedStars.Add(star);
        UpdateUI();
    }

    public void PickupStar(Star star)
    {
        if (star == null) return;

        if (IsFull())
        {
            Debug.Log("Envanter dolu!");
            return;
        }

        if (star.anyoneCanPickup || star.isDarkColor == isBlackPlayer)
        {
            carriedStars.Add(star);
            star.gameObject.SetActive(false);

            UpdateUI();

            Debug.Log("Yıldız alındı. Toplam: " + carriedStars.Count);
        }
        else
        {
            Debug.Log("Bu yıldız benim rengimde değil!");
        }
    }

    public void DropStar(Vector3 dropPos)
    {
        Star lastStar = GetLastStar();

        if (lastStar == null)
            return;

        carriedStars.Remove(lastStar);

        lastStar.gameObject.SetActive(true);
        lastStar.transform.position = dropPos;

        UpdateUI();

        Debug.Log("Yıldız bırakıldı. Kalan: " + carriedStars.Count);
    }

    public void UpdateUI()
    {
        if (slotIcon == null) return;

        Star lastStar = GetLastStar();

        if (lastStar != null)
        {
            slotIcon.sprite = lastStar.inventoryIcon;
            slotIcon.enabled = true;
        }
        else
        {
            slotIcon.sprite = null;
            slotIcon.enabled = false;
        }
    }
}