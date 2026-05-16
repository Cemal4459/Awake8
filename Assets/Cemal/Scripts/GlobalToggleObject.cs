using UnityEngine;

public class GlobalToggleObject : MonoBehaviour
{
    [Header("Hareket Ayarları")]
    public Vector3 posA; // Kapalı/Başlangıç konumu
    public Vector3 posB; // Açık/Hedef konumu
    public float speed = 5f;

    [Header("Durum")]
    public bool isToggled = false; // Butona basıldı mı?

    private void Update()
    {
        // Hedef konumu belirle
        Vector3 targetPos = isToggled ? posB : posA;
        
        // Obje yumuşak bir şekilde hedefe gitsin
        transform.localPosition = Vector3.Lerp(transform.localPosition, targetPos, Time.deltaTime * speed);
    }

    public void Toggle()
    {
        isToggled = !isToggled;
    }
}