using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class SceneTransition : MonoBehaviour
{
    public CanvasGroup fadeOverlay;
    public float fadeDuration = 0.8f; 

    void Start()
    {
        
        fadeOverlay.alpha = 1f;
        StartCoroutine(FadeIn());
    }

    IEnumerator FadeIn()
    {
        
        fadeOverlay.alpha = 1f;
        fadeOverlay.blocksRaycasts = true;

        float t = 0;
        while (t < fadeDuration)
        {
            t += Time.deltaTime;
            float progress = t / fadeDuration;
            float smooth = progress * progress * (3f - 2f * progress);
            fadeOverlay.alpha = 1f - smooth;
            yield return null;
        }

        fadeOverlay.alpha = 0f;
        fadeOverlay.blocksRaycasts = false; 
    }

    public void LoadScene(string sceneName)
    {
        StartCoroutine(FadeOutAndLoad(sceneName));
    }

    IEnumerator FadeOutAndLoad(string sceneName)
    {
        fadeOverlay.blocksRaycasts = true;

        float t = 0;
        while (t < fadeDuration)
        {
            t += Time.deltaTime;
            float progress = t / fadeDuration;
            float smooth = progress * progress * (3f - 2f * progress);
            fadeOverlay.alpha = smooth; 
            yield return null;
        }

        fadeOverlay.alpha = 1f;
        SceneManager.LoadScene(sceneName);
    }
}