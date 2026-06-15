using System.Collections;
using UnityEngine;

public class PopupTransition : MonoBehaviour
{
    public CanvasGroup dimOverlay;
    public CanvasGroup popupPanel;

    public float fadeDuration = 0.25f;
    public float scaleStart = 0.8f;

    void Start()
    {
        HideInstant();
    }

    public void ShowPopup()
    {
        StopAllCoroutines();
        gameObject.SetActive(true);
        StartCoroutine(FadeIn());
    }

    public void HidePopup()
    {
        StopAllCoroutines();
        StartCoroutine(FadeOut());
    }

    void HideInstant()
    {
        dimOverlay.alpha = 0;
        dimOverlay.blocksRaycasts = false;

        popupPanel.alpha = 0;
        popupPanel.blocksRaycasts = false;

        popupPanel.transform.localScale = Vector3.one * scaleStart;
    }

    IEnumerator FadeIn()
    {
        float t = 0;

        dimOverlay.blocksRaycasts = true;
        popupPanel.blocksRaycasts = true;
        popupPanel.interactable = true;

        while (t < fadeDuration)
        {
            t += Time.deltaTime;
            float p = t / fadeDuration;

            dimOverlay.alpha = Mathf.Lerp(0, 0.6f, p);
            popupPanel.alpha = Mathf.Lerp(0, 1, p);

            popupPanel.transform.localScale =
                Vector3.Lerp(Vector3.one * scaleStart, Vector3.one, p);

            yield return null;
        }
    }

    IEnumerator FadeOut()
    {
        float t = 0;

        while (t < fadeDuration)
        {
            t += Time.deltaTime;
            float p = t / fadeDuration;

            dimOverlay.alpha = Mathf.Lerp(0.6f, 0, p);
            popupPanel.alpha = Mathf.Lerp(1, 0, p);

            popupPanel.transform.localScale =
                Vector3.Lerp(Vector3.one, Vector3.one * scaleStart, p);

            yield return null;
        }

        dimOverlay.blocksRaycasts = false;
        popupPanel.blocksRaycasts = false;
        popupPanel.interactable = false;
    }
}
