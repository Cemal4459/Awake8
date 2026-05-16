using UnityEngine;
using UnityEngine.SceneManagement; // Sahne geçişi için

public class CreditsManager : MonoBehaviour

{
    public SceneFader sceneFader;
    void Update()
    {
        // Oyuncu ESC'ye bastığında Ana Menüye döner
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            SceneManager.LoadScene("MainMenu"); // Ana menü sahnesinin adı neyse onu yaz
        }
    }
}