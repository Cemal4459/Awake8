using UnityEngine;

public class RoomButton : MonoBehaviour
{
    public Room targetRoom;

    public void GoRoom()
    {
        RoomManager.Instance.GoToRoom(targetRoom);
    }
}