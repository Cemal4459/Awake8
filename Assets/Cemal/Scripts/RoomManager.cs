using UnityEngine;

public class RoomManager : MonoBehaviour
{
    public static RoomManager Instance;

    public Transform whitePlayer;
    public Transform blackPlayer;

    public Room[] rooms;

    private void Awake()
    {
        Instance = this;
    }

    private void Start()
    {
        if (rooms == null || rooms.Length == 0)
        {
            Debug.LogError("RoomManager: Rooms array boş!");
            return;
        }

        foreach (Room room in rooms)
        {
            room.isUnlocked = false;
        }

        rooms[0].isUnlocked = true;

        if (RoomUIManager.Instance != null)
        {
            RoomUIManager.Instance.RefreshButtons();
        }
    }
    private void Update()
{
    // Test amaçlı: L tuşuna basınca tüm odaları aç
    if (Input.GetKeyDown(KeyCode.L))
    {
        foreach (Room room in rooms)
        {
            room.isUnlocked = true;
        }
        if (RoomUIManager.Instance != null) RoomUIManager.Instance.RefreshButtons();
        Debug.Log("TÜM ODALAR TEST İÇİN AÇILDI!");
    }
}

    public void GoToRoom(Room targetRoom)
    {
        if (targetRoom == null) return;

        if (!targetRoom.isUnlocked)
        {
            Debug.Log("This room is locked!");
            return;
        }

        MoveToRoom(targetRoom);
    }

    public void UnlockAndGoToRoom(Room targetRoom)
    {
        if (targetRoom == null) return;

        targetRoom.isUnlocked = true;

        if (RoomUIManager.Instance != null)
        {
            RoomUIManager.Instance.RefreshButtons();
        }

        MoveToRoom(targetRoom);
    }

    private void MoveToRoom(Room targetRoom)
    {
        // GÜVENLİK KONTROLLERİ: Hata almanı önler
        if (targetRoom.spawnPoint == null) {
            Debug.LogError(targetRoom.gameObject.name + " odasında Spawn Point atanmamış!");
            return;
        }
        if (whitePlayer == null || blackPlayer == null) {
            Debug.LogError("RoomManager: Karakterler (White/Black Player) atanmamış!");
            return;
        }

        // Kamera sistemi var mı kontrol et
        if (CameraRoomSystem.Instance != null)
            CameraRoomSystem.Instance.MoveToRoom(targetRoom.transform.position);

        Vector3 spawn = targetRoom.spawnPoint.position;

        whitePlayer.position = spawn + new Vector3(-0.5f, 0f, 0f);
        blackPlayer.position = spawn + new Vector3(0.5f, 0f, 0f);
    }
}