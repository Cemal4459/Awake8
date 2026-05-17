using UnityEngine;
using UnityEngine.UI;
using System.Collections;

public class EndingTrigger : MonoBehaviour
{
    [Header("UI")]
    public Image fadeImage;
    public GameObject endingScreen;

    [Header("Fade")]
    public float fadeDuration = 2f;

    private bool triggered = false;

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (triggered) return;

        if (other.CompareTag("Player"))
        {
            triggered = true;
            StartCoroutine(EndingSequence());
        }
    }

    private IEnumerator EndingSequence()
    {
        // Fade to black
        float timer = 0f;

        Color color = fadeImage.color;

        while (timer < fadeDuration)
        {
            timer += Time.deltaTime;

            float alpha = Mathf.Lerp(0f, 1f, timer / fadeDuration);

            fadeImage.color = new Color(color.r, color.g, color.b, alpha);

            yield return null;
        }

        // Final ekranını aç
        if (endingScreen != null)
        {
            endingScreen.SetActive(true);
        }

        Time.timeScale = 0f;
    }
}