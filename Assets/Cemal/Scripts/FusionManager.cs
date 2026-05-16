using UnityEngine;

public class FusionManager : MonoBehaviour
{
    [Header("Referanslar")]
    public GameObject whitePlayer;
    public GameObject blackPlayer;
    public GameObject fusionBall;

    [Header("Ayarlar")]
    public float fusionDistance = 1.5f; 
    public bool isFused = false;
    public bool canFuse = false;

    private void Start()
    {
        if (fusionBall != null) fusionBall.SetActive(false);
    }

    private void Update()
    {
        // Klavyeden T kontrolü
        if (Input.GetKeyDown(KeyCode.T))
        {
            ToggleFusion();
        }
    }

    // Bu fonksiyonu hem klavye hem de UI Butonu çağırabilir
    public void ToggleFusion()
    {
        if (!isFused)
        {
            TryFusion();
        }
        else
        {
            DeFuse();
        }
    }

    void TryFusion()
    {
        // Mesafe kontrolü
        float dist = Vector2.Distance(whitePlayer.transform.position, blackPlayer.transform.position);

        if (dist <= fusionDistance)
        {
            isFused = true;
            
            // Karakterlerin tam ortasını bul
            Vector3 centerPos = (whitePlayer.transform.position + blackPlayer.transform.position) / 2;
            
            // Karakterleri kapat
            whitePlayer.SetActive(false);
            blackPlayer.SetActive(false);

            // Topu aç ve konumu ayarla
            fusionBall.SetActive(true);
            fusionBall.transform.position = centerPos;

            Debug.Log("FÜZYON BAŞARILI!");
        }
        else
        {
            Debug.Log("Karakterler birleşmek için çok uzak!");
        }
    }

    void DeFuse()
    {
        // Tavan kontrolü (OverlapBox)
        Vector2 characterSize = new Vector2(0.4f, 0.8f);
        Vector2 checkPos = (Vector2)fusionBall.transform.position + new Vector2(0, 0.2f);
        bool isBlocked = Physics2D.OverlapBox(checkPos, characterSize, 0, LayerMask.GetMask("Ground"));

        if (!isBlocked)
        {
            isFused = false;
            
            // Karakterleri topun olduğu yere geri getir ve aç
            whitePlayer.transform.position = fusionBall.transform.position;
            blackPlayer.transform.position = fusionBall.transform.position;
            
            whitePlayer.SetActive(true);
            blackPlayer.SetActive(true);
            
            fusionBall.SetActive(false);
            Debug.Log("Ayrılma Güvenli.");
        }
        else
        {
            Debug.LogWarning("Tavan çok alçak, ayrılamazsın!");
        }
    }

    private void OnDrawGizmosSelected()
    {
        if (fusionBall != null)
        {
            Gizmos.color = Color.red;
            Vector3 checkPos = fusionBall.transform.position + new Vector3(0, 0.2f, 0);
            Gizmos.DrawWireCube(checkPos, new Vector3(0.4f, 0.8f, 0));
        }
    }
}