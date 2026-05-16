using UnityEngine;

public class UnlockFusion : MonoBehaviour
{
    private void OnTriggerEnter2D(Collider2D other)
    {
        // Karakterlerden biri (veya top) bu alana girerse
        if (other.CompareTag("Player"))
        {
            // FusionManager'ı sahnede bul ve mekaniği aç
            FusionManager fm = FindFirstObjectByType<FusionManager>();
            if (fm != null)
            {
                fm.canFuse = true;
                Debug.Log("YENİ YETENEK: Birleşme artık aktif!");
                
                // Bir kez açıldıktan sonra tetikleyiciyi yok et
                Destroy(gameObject);
            }
        }
    }
}