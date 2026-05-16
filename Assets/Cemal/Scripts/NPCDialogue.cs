using UnityEngine;
using TMPro;
using System.Collections;

public class NPCDialogue : MonoBehaviour
{
    [Header("Referanslar")]
    public GameObject dialogueCanvas;
    public TextMeshProUGUI dialogueText;

    [Header("Mesaj Ayarları")]
    [TextArea(3, 10)]
    public string npcMessage = "Hoş geldin... Işığı ancak birleşerek bulabilirsiniz.";
    public float typingSpeed = 0.05f;

    private Coroutine typingCoroutine;

    private void Start()
    {
        if (dialogueCanvas != null) dialogueCanvas.SetActive(false);
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            dialogueCanvas.SetActive(true);
            if (typingCoroutine != null) StopCoroutine(typingCoroutine);
            typingCoroutine = StartCoroutine(TypeText());
        }
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            if (typingCoroutine != null) StopCoroutine(typingCoroutine);
            dialogueCanvas.SetActive(false);
        }
    }

    IEnumerator TypeText()
    {
        dialogueText.text = "";

        foreach (char letter in npcMessage.ToCharArray())
        {
            dialogueText.text += letter;
            
            // HİÇBİR DOSYA OLMADAN SES ÜRETEN FONKSİYON
            PlayTypewriterTick(); 

            yield return new WaitForSeconds(typingSpeed);
        }
        typingCoroutine = null;
    }

    // --- SES ÜRETME SİHİRBAZI ---
    void PlayTypewriterTick()
    {
        // Geçici bir ses objesi oluşturur ve işi bitince siler
        GameObject tempAudio = new GameObject("TempTick");
        AudioSource source = tempAudio.AddComponent<AudioSource>();
        
        // Çok kısa bir pıtırtı sesi yaratmak için bir AudioClip oluşturuyoruz
        int sampleRate = 44100;
        float duration = 0.02f; // Sadece 0.02 saniye (çok kısa!)
        AudioClip tickClip = AudioClip.Create("Tick", (int)(sampleRate * duration), 1, sampleRate, false);
        
        float[] samples = new float[tickClip.samples];
        for (int i = 0; i < samples.Length; i++)
        {
            // Beyaz gürültü (white noise) üreterek tık sesi efekti veriyoruz
            samples[i] = Random.Range(-0.1f, 0.1f) * (1 - (float)i / samples.Length);
        }
        
        tickClip.SetData(samples, 0);
        source.clip = tickClip;
        source.pitch = Random.Range(1.2f, 1.8f); // Sesi biraz incelterek daktiloya benzetiyoruz
        source.volume = 0.2f;
        source.Play();
        
        // Ses çalınca objeyi yok et
        Destroy(tempAudio, duration + 0.1f);
    }
}