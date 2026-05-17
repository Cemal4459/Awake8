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

    [Header("Thought Bubble Transition")]
    public GameObject nokta1;
    public GameObject nokta2;
    public GameObject dusunceBalonu;
    public RectTransform levelResmi;
    public float gecisSuresi = 1f;
    public float hedefScaleDegeri = 10f;

    private bool clicked = false;

    public void ChangeImage()
    {
        if (clicked) return;

        clicked = true;

        if (image != null && pressedSprite != null)
        {
            image.sprite = pressedSprite;
        }

        StartCoroutine(LoadSceneAfterDelay());
    }

    private IEnumerator LoadSceneAfterDelay()
    {
        yield return new WaitForSeconds(delayBeforeLoad);

        if (nokta1 != null)
        {
            nokta1.SetActive(true);
        }

        yield return new WaitForSeconds(0.2f);

        if (nokta2 != null)
        {
            nokta2.SetActive(true);
        }

        yield return new WaitForSeconds(0.2f);

        if (dusunceBalonu != null)
        {
            dusunceBalonu.SetActive(true);
        }

        yield return new WaitForSeconds(0.3f);

        if (levelResmi != null)
        {
            Vector3 baslangicPos = levelResmi.position;
            Vector3 baslangicScale = levelResmi.localScale;
            Vector3 hedefPos = new Vector3(
                Screen.width / 2f,
                Screen.height / 2f,
                levelResmi.position.z);
            Vector3 hedefScale = new Vector3(hedefScaleDegeri, hedefScaleDegeri, hedefScaleDegeri);
            float elapsedTime = 0f;

            while (elapsedTime < gecisSuresi)
            {
                elapsedTime += Time.deltaTime;
                float t = Mathf.Clamp01(elapsedTime / gecisSuresi);

                levelResmi.position = Vector3.Lerp(baslangicPos, hedefPos, t);
                levelResmi.localScale = Vector3.Lerp(baslangicScale, hedefScale, t);

                yield return null;
            }
        }

        SceneManager.LoadScene(sceneName);
    }
}
