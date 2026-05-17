using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class IrisSceneTransition : MonoBehaviour
{
    [Header("References")]
    public Image transitionImage;

    [Header("Settings")]
    public float closeDuration = 0.6f;
    public float openDuration = 0.6f;
    public float maxRadius = 1.5f;
    public float minRadius = 0f;

    private Material transitionMaterial;

    private void Awake()
    {
        transitionMaterial = transitionImage.material;
    }

    private void Start()
    {
        StartCoroutine(Open());
    }

    public void LoadSceneWithIris(string sceneName)
    {
        StartCoroutine(LoadSceneRoutine(sceneName));
    }

    private IEnumerator LoadSceneRoutine(string sceneName)
    {
        yield return Close();

        SceneManager.LoadScene(sceneName);
    }

    private IEnumerator Open()
    {
        float timer = 0f;

        while (timer < openDuration)
        {
            timer += Time.deltaTime;
            float t = timer / openDuration;

            float radius = Mathf.Lerp(minRadius, maxRadius, t);
            transitionMaterial.SetFloat("_Radius", radius);

            yield return null;
        }

        transitionMaterial.SetFloat("_Radius", maxRadius);
    }

    private IEnumerator Close()
    {
        float timer = 0f;

        while (timer < closeDuration)
        {
            timer += Time.deltaTime;
            float t = timer / closeDuration;

            float radius = Mathf.Lerp(maxRadius, minRadius, t);
            transitionMaterial.SetFloat("_Radius", radius);

            yield return null;
        }

        transitionMaterial.SetFloat("_Radius", minRadius);
    }
}