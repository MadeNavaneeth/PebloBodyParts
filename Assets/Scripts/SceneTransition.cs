using UnityEngine;
using UnityEngine.SceneManagement;
using System.Collections;

public class SceneTransition : MonoBehaviour
{
    public CanvasGroup fadeCanvas;
    public float fadeDuration = 1f;

    private void Start()
    {
        StartCoroutine(FadeIn());
    }

    public void LoadScene(string sceneName)
    {
        StartCoroutine(FadeOutAndLoad(sceneName));
    }

    IEnumerator FadeIn()
{
    fadeCanvas.blocksRaycasts = true;

    fadeCanvas.alpha = 1f;
    while (fadeCanvas.alpha > 0)
    {
        fadeCanvas.alpha -= Time.deltaTime / fadeDuration;
        yield return null;
    }

    fadeCanvas.blocksRaycasts = false;
}

IEnumerator FadeOutAndLoad(string sceneName)
{
    fadeCanvas.blocksRaycasts = true;

    while (fadeCanvas.alpha < 1)
    {
        fadeCanvas.alpha += Time.deltaTime / fadeDuration;
        yield return null;
    }

    SceneManager.LoadScene(sceneName);
}

}
