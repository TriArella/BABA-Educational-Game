using System.Collections;
using UnityEngine;

public class PopupAnimator : MonoBehaviour
{
    public CanvasGroup canvasGroup;
    public RectTransform popupTransform;

    public float fadeDuration = 0.25f;
    public float scaleStart = 0.8f;

    void Awake()
    {
        HideInstant();
    }

    public void ShowSmooth()
    {
        StopAllCoroutines();
        StartCoroutine(ShowRoutine());
    }

    public void HideSmooth()
    {
        StopAllCoroutines();
        StartCoroutine(HideRoutine());
    }

    IEnumerator ShowRoutine()
    {
        canvasGroup.alpha = 0;
        popupTransform.localScale = Vector3.one * scaleStart;

        float t = 0;
        while (t < fadeDuration)
        {
            t += Time.deltaTime;
            float progress = t / fadeDuration;

            canvasGroup.alpha = progress;
            popupTransform.localScale = Vector3.one * Mathf.Lerp(scaleStart, 1f, progress);

            yield return null;
        }

        canvasGroup.alpha = 1;
        popupTransform.localScale = Vector3.one;
    }

    IEnumerator HideRoutine()
    {
        float t = 0;

        while (t < fadeDuration)
        {
            t += Time.deltaTime;
            float progress = t / fadeDuration;

            canvasGroup.alpha = 1 - progress;
            popupTransform.localScale = Vector3.one * Mathf.Lerp(1f, scaleStart, progress);

            yield return null;
        }

        canvasGroup.alpha = 0;
        canvasGroup.interactable = false;
        canvasGroup.blocksRaycasts = false;
    }
    public void HideInstant()
    {
        canvasGroup.alpha = 0;
        popupTransform.localScale = Vector3.one;
    }
}