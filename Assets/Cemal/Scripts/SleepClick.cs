using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using System.Collections;

public class SleepClick : MonoBehaviour
{
    public Image image;
    public Sprite pressedSprite;

    [Header("Scene")]
    public string sceneName = "Awake1";

    [Header("Delay")]
    public float delayBeforeLoad = 1f;

    private bool clicked = false;

    public void ChangeImage()
    {
        if (clicked) return;

        clicked = true;

        image.sprite = pressedSprite;

        StartCoroutine(LoadSceneAfterDelay());
    }

    private IEnumerator LoadSceneAfterDelay()
    {
        yield return new WaitForSeconds(delayBeforeLoad);

        SceneManager.LoadScene(sceneName);
    }
}