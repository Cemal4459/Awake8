using UnityEngine;
using UnityEngine.Rendering.Universal; // URP 2D Işıkları için bu şart!

public class LightFlicker : MonoBehaviour
{
    private Light2D _light;
    
    [Header("Işık Ayarları")]
    [SerializeField] private float minIntensity = 0.8f;
    [SerializeField] private float maxIntensity = 1.2f;
    [SerializeField] [Range(0.01f, 0.2f)] private float flickerSpeed = 0.05f;

    void Start()
    {
        // Önce aynı objede arıyor, bulamazsa alt objelere bakıyor
        _light = GetComponent<Light2D>();
        
        if (_light == null)
        {
            _light = GetComponentInChildren<Light2D>();
        }

        if (_light == null)
        {
            Debug.LogError("Hata: Bu objede veya alt objelerinde 'Light 2D' (Sprite/Global/Spot) bulunamadı! Lütfen scripti ışık objesine atın.");
        }
    }

    void Update()
    {
        // Eğer ışık hala null ise (hata varsa) Update çalışmaz, böylece konsol dolmaz
        if (_light == null) return;

        // Daha yumuşak bir titreme için Lerp ve Random kullanımı
        float targetIntensity = Random.Range(minIntensity, maxIntensity);
        _light.intensity = Mathf.Lerp(_light.intensity, targetIntensity, flickerSpeed);
    }
}