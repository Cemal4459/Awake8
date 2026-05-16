using UnityEngine;

public class RoomTransition : MonoBehaviour
{
    public Room targetRoom;

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (!other.CompareTag("Player"))
            return;

        RoomManager.Instance.UnlockAndGoToRoom(targetRoom);
    }
}