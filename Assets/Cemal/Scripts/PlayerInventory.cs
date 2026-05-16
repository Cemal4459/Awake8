using UnityEngine;
using UnityEngine.UI;

public class PlayerInventory : MonoBehaviour
{
    public Star carriedStar;
    public bool isBlackPlayer; // Karakter Siyah ise TİKLE.
    
    [Header("UI Ayarı")]
    public Image slotIcon; // İtem box.png içindeki boş Image objesi.

    public bool HasStar()
    {
        return carriedStar != null;
    }

public void PickupStar(Star star)
{
    // EĞER yıldız "herkes alabilir" olarak işaretliyse VEYA renkler tutuyorsa al
    if ((star.anyoneCanPickup || star.isDarkColor == isBlackPlayer) && carriedStar == null)
    {
        carriedStar = star;
        star.gameObject.SetActive(false);
        UpdateUI();
    }
    else
    {
        Debug.Log("Bu yıldız benim rengimde değil ve ortak bir anahtar da değil!");
    }
}

    public void DropStar(Vector3 dropPos)
    {
        if (carriedStar != null)
        {
            carriedStar.gameObject.SetActive(true);
            carriedStar.transform.position = dropPos;
            carriedStar = null;
            UpdateUI();
        }
    }

    public void UpdateUI()
    {
        if (slotIcon == null) return;

        if (carriedStar != null)
        {
            slotIcon.sprite = carriedStar.inventoryIcon;
            slotIcon.enabled = true;
        }
        else
        {
            slotIcon.enabled = false;
        }
    }
}