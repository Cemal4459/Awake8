using UnityEngine;

public class MusicManager : MonoBehaviour
{
    private static MusicManager instance;

    private void Awake()
    {
        // Eğer zaten varsa yenisini yok et
        if (instance != null && instance != this)
        {
            Destroy(gameObject);
            return;
        }

        instance = this;

        // Sahne değişince yok olmasın
        DontDestroyOnLoad(gameObject);
    }
}