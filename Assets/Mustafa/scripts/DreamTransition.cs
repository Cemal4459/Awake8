using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class DreamTransition : MonoBehaviour
{
    [Header("UI Objeleri")]
    public GameObject dusunceBalonu;
    public RectTransform levelResmi;

    [Header("Ayarlar")]
    public float buyumeHizi = 5f; // Resmin ne kadar hızlı büyüyeceği
    public string gidilecekSahneAdi = "Level_1"; // Cemal ilk sahnenin adını ne koyduysa o

    // Butona tıklandığında bu fonksiyon çalışacak
    public void OyunaGecisiBaslat()
    {
        StartCoroutine(GecisAnimasyonu());
    }

    private IEnumerator GecisAnimasyonu()
    {
        // 1. Düşünce balonunu ve resmi görünür yap
        dusunceBalonu.SetActive(true);

        // 2. Oyuncunun balonu idrak etmesi için yarım saniye bekle
        yield return new WaitForSeconds(0.5f);

        // 3. Level resmi ekranı kaplayana kadar büyüsün
        Vector3 hedefBoyut = new Vector3(30f, 30f, 30f); // Ekranı yutacak kadar büyük bir değer

        while (levelResmi.localScale.x < hedefBoyut.x)
        {
            // Zamanla yavaşça büyüt
            levelResmi.localScale = Vector3.MoveTowards(levelResmi.localScale, hedefBoyut, buyumeHizi * Time.deltaTime);
            yield return null; // Bir sonraki frame'i bekle
        }

        // 4. Ekran tamamen level resmiyle kaplanınca yeni sahneye geç
        SceneManager.LoadScene(gidilecekSahneAdi);
    }
}