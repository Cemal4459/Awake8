using UnityEngine;

public class EndingManager : MonoBehaviour
{
    public GameObject endingScreen;

    private void Start()
    {
        if (endingScreen != null)
        {
            endingScreen.SetActive(true);
        }

        // Oyunu durdur
        Time.timeScale = 0f;

        Debug.Log("OYUN BİTTİ");
    }
}