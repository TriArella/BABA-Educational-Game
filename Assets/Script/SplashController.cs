using System.Collections;
using System.Collections.Generic;
using System.Threading;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class SplashController : MonoBehaviour
{
    public GameObject logo;
    public GameObject matahari;

    public GameObject angka123;
    public GameObject angka456;
    public GameObject angka789;

    public Image fadeImage;

    private Vector3 logoStartPos;
    private Vector3 matahariStartScale;

    float timer = 0f;
    
    void Start()
    {
        logoStartPos = logo.transform.position;
        matahariStartScale = matahari.transform.localScale;

        StartCoroutine(SplashSequence());
    }

    void Update()
    {
        timer += Time.deltaTime;
        float duration = 1.5f;
        float progress = Mathf.Clamp01(timer / duration);

        float smooth = 1 - Mathf.Pow(1 - progress, 2);

        float yOffset = Mathf.Sin(Time.time * 1.5f) * Mathf.Lerp(15f, 0f, smooth);
        logo.transform.position = logoStartPos + new Vector3(0, yOffset, 0);

        float scaleOffset = Mathf.Sin(Time.time * 1.5f) * Mathf.Lerp(0.1f, 0f, smooth);
        float finalScale = 1 + scaleOffset;
        matahari.transform.localScale = matahariStartScale * finalScale;

        if (progress >= 1f)
        {
            logo.transform.position = logoStartPos;
            matahari.transform.localScale = matahariStartScale;

            enabled = false;
        }
    }

    IEnumerator SplashSequence()
    {
        yield return new WaitForSeconds(0.5f);
        angka123.SetActive(true);

        yield return new WaitForSeconds(0.7f);
        angka456.SetActive(true);

        yield return new WaitForSeconds(0.7f);
        angka789.SetActive(true);

        yield return new WaitForSeconds(1.1f);

        yield return StartCoroutine(FadeOut());
        SceneManager.LoadScene("MainMenu");
    }

    IEnumerator FadeOut()
    {
        float duration = 0.8f;
        float timer = 0f;

        Color color = fadeImage.color;

        while (timer < duration)
        {
            timer += Time.deltaTime;
            float alpha = Mathf.Lerp(0, 1, timer / duration);

            fadeImage.color = new Color(color.r, color.g, color.b, alpha);

            yield return null;
        }
    }
}
