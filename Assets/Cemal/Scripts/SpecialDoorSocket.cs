using UnityEngine;

public class SpecialDoorSocket : DoorSocket
{
    [Header("Bu Kapıya Özel Engel")]
    public GlobalToggleObject linkedHazard;

    protected override void PlaceStar(PlayerInventory playerInv, Star star)
    {
        // Önce normal kapı işlemlerini yap
        base.PlaceStar(playerInv, star);

        // Sonra engeli tetikle
        if (linkedHazard != null)
        {
            linkedHazard.Toggle();
            Debug.Log("Özel Kapı: Engel açıldı!");
        }
    }

    protected override void RemoveStar(PlayerInventory playerInv)
    {
        // Önce normal kapı işlemlerini yap
        base.RemoveStar(playerInv);

        // Sonra engeli eski haline getir
        if (linkedHazard != null)
        {
            linkedHazard.Toggle();
            Debug.Log("Özel Kapı: Engel kapandı!");
        }
    }
}