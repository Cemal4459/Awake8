using UnityEngine;

public class CameraRoomSystem : MonoBehaviour
{
    public static CameraRoomSystem Instance;

    private void Awake()
    {
        Instance = this;
    }

    public void MoveToRoom(Vector3 roomPosition)
    {
        transform.position = new Vector3(
            roomPosition.x,
            roomPosition.y,
            transform.position.z
        );
    }
}