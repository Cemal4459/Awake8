using UnityEngine;
using UnityEngine.SceneManagement;

public class LevelExit : MonoBehaviour
{
    [Header("Next Scene")]
    public string nextSceneName = "Awake2";

    private bool triggered = false;

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (triggered) return;

        if (other.CompareTag("Player"))
        {
            triggered = true;

            Debug.Log("Level tamamlandı. Yeni sahne yükleniyor.");

            SceneManager.LoadScene(nextSceneName);
        }
    }
}