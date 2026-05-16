using UnityEngine;
using UnityEngine.SceneManagement; // Sahne yönetimi için şart

public class MainMenuManager : MonoBehaviour
{
    [Header("Sahne İsimleri")]
    public string gameSceneName = "MainScene"; // Play'e basınca açılacak sahne
    public string creditsSceneName = "CreditsScene"; // Credits sahnen varsa
    public SceneFader sceneFader;

    public void PlayGame()
    {
        // Oyunu başlatır
        SceneManager.LoadScene(gameSceneName);
        Debug.Log("Oyun Başlatılıyor...");
    }

    public void OpenCredits()
    {
        // Eğer ayrı bir Credits sahnen varsa onu açar
        // Eğer sadece bir panel açacaksan burayı ona göre düzenleyebiliriz
        if (!string.IsNullOrEmpty(creditsSceneName))
        {
            SceneManager.LoadScene(creditsSceneName);
        }
        Debug.Log("Yapımcılar Ekranı Açılıyor...");
    }

    public void QuitGame()
    {
        // Oyunu tamamen kapatır
        Debug.Log("Oyundan Çıkılıyor...");
        Application.Quit();

        // Editor'da çalışırken kapandığını anlamak için:
        #if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
        #endif
    }
}