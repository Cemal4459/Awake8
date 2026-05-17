using UnityEngine;
using TMPro;
using System.Collections;

public class LetterInteract : MonoBehaviour
{
    [Header("UI")]
    public GameObject letterPanel;
    public TMP_Text letterText;

    [Header("Yazı")]
    [TextArea(4, 10)]
    public string fullText;

    public float typeSpeed = 0.04f;

    private Coroutine typingCoroutine;

    private void Start()
    {
        if (letterPanel != null)
            letterPanel.SetActive(false);

        if (letterText != null)
            letterText.text = "";
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (!other.CompareTag("Player")) return;

        OpenLetter();
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        if (!other.CompareTag("Player")) return;

        CloseLetter();
    }

    private void OpenLetter()
    {
        if (letterPanel != null)
            letterPanel.SetActive(true);

        if (typingCoroutine != null)
            StopCoroutine(typingCoroutine);

        typingCoroutine = StartCoroutine(TypeText());
    }

    private void CloseLetter()
    {
        if (typingCoroutine != null)
            StopCoroutine(typingCoroutine);

        if (letterPanel != null)
            letterPanel.SetActive(false);

        if (letterText != null)
            letterText.text = "";
    }

    private IEnumerator TypeText()
    {
        letterText.text = "";

        foreach (char c in fullText)
        {
            letterText.text += c;

            yield return new WaitForSeconds(typeSpeed);
        }
    }
}