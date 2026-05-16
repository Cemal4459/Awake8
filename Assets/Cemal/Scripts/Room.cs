using UnityEngine;

public class Room : MonoBehaviour
{
    public int roomIndex;
    public Transform spawnPoint; // BURAYI KONTROL ET!

    [HideInInspector]
    public bool isUnlocked = false;
}