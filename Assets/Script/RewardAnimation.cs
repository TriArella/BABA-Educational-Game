using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class RewardAnimation : MonoBehaviour
{
    public GameObject start1;
    public GameObject start2;
    public GameObject start3;

    public GameObject trophy;
    public GameObject congratulations;

    public CanvasGroup buttonMainLagi;
    public CanvasGroup buttonHome;
    public CanvasGroup buttonExit;

    float floatSpeed = 2f;
    float floatAmount = 5f;

    Vector3 startPos;

    void Start()
    {
        startPos = trophy.transform.localPosition;
        StartCoroutine(PlayReward());
    }

    void Update()
    {
        float y = Mathf.Sin(Time.time * floatSpeed) * floatAmount;
        trophy.transform.localPosition = startPos + new Vector3(0, y, 0);
        start1.transform.Rotate(0, 0, 40 * Time.deltaTime);
        start2.transform.Rotate(0, 0, 40 * Time.deltaTime);
        start3.transform.Rotate(0, 0, 40 * Time.deltaTime);
        buttonMainLagi.transform.localScale =Vector3.one + Vector3.one * Mathf.Sin(Time.time * 3f) * 0.03f;
    }
    IEnumerator PlayReward()
    {
        yield return new WaitForSeconds(3f);

        yield return StartCoroutine(PopAnimation(start1));
        yield return new WaitForSeconds(0.4f);

        yield return StartCoroutine(PopAnimation(start2));
        yield return new WaitForSeconds(0.4f);

        yield return StartCoroutine(PopAnimation(start3));
        yield return new WaitForSeconds(0.5f);

        yield return StartCoroutine(PopAnimation(trophy));
        yield return new WaitForSeconds(0.5f);

        yield return StartCoroutine(PopAnimation(congratulations));
        yield return StartCoroutine(WiggleAnimation(congratulations));
        yield return new WaitForSeconds(0.5f);

        yield return StartCoroutine(FadeButton(buttonMainLagi));
        yield return StartCoroutine(FadeButton(buttonHome));
        yield return StartCoroutine(FadeButton(buttonExit));
    }

    IEnumerator PopAnimation(GameObject obj)
    {
        float time = 0f;
        float duration = 0.35f;

        Vector3 start = Vector3.zero;
        Vector3 mid = Vector3.one * 1.35f;
        Vector3 end = Vector3.one;

        while (time < duration)
        {
            time += Time.deltaTime;
            float t = time / duration;

            if (t < 0.5f)
                obj.transform.localScale = Vector3.Lerp(start, mid, t * 2);
            else
                obj.transform.localScale = Vector3.Lerp(mid, end, (t - 0.5f) * 2);
            yield return null;
        }
        obj.transform.localScale = end;
    }
    IEnumerator WiggleAnimation(GameObject obj)
    {
        float duration = 0.5f;
        float time = 0;
        float angle = 8f;

        while (time < duration)
        {
            time += Time.deltaTime;
            float rot = Mathf.Sin(time * 20f) * angle;
            obj.transform.rotation = Quaternion.Euler(0, 0, rot);
            yield return null;
        }
        obj.transform.rotation = Quaternion.identity;
    }

    IEnumerator FadeButton(CanvasGroup button)
    {
        float time = 0;
        float duration = 0.5f;

        Vector3 startScale = Vector3.one * 0.7f;
        Vector3 endScale = Vector3.one;

        button.transform.localScale = startScale;

        while (time < duration)
        {
            time += Time.deltaTime;
            float t = time / duration;

            button.alpha = Mathf.Lerp(0, 1, t);
            button.transform.localScale = Vector3.Lerp(startScale, endScale, t);

            yield return null;
        }

        button.alpha = 1;
        button.transform.localScale = endScale;
    }
}
