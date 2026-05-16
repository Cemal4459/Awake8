using UnityEngine;

public class Star : MonoBehaviour
{
    public StarColor starColor;
    public bool isDarkColor; // Inspector'dan: Kırm./Yeş./Kahve. için TİKLE, Sarı/Mavi/Turun. için BOŞ bırak.
    public Sprite inventoryIcon; // UI'da görünecek olan o güzel 2D görselin.

    [HideInInspector]
    public bool isInsertedInDoor = false;

    public bool anyoneCanPickup = false; // Bunu Inspector'dan tiklersen herkes alabilir.
}