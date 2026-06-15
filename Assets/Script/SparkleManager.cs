using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class SparkleManager : MonoBehaviour
{
    public GameObject sparklePrefab;
    public RectTransform canvas;

    public int sparkleCount = 40;
    public float sparkleDuration = 5f;

    void Start()
    {
        StartCoroutine(SpawnSparkles());
    }

    IEnumerator SpawnSparkles()
    {
        for (int i = 0; i < sparkleCount; i++)
        {
            SpawnSparkle();
        }

        yield return new WaitForSeconds(sparkleDuration);
    }

    void SpawnSparkle()
    {
        GameObject s = Instantiate(sparklePrefab, canvas);

        RectTransform rt = s.GetComponent<RectTransform>();
        Image img = s.GetComponent<Image>();

        float startX = Random.Range(-900f, 900f);
        float startY = 800f;

        rt.anchoredPosition = new Vector2(startX, startY);

        StartCoroutine(AnimateSparkle(rt, img));
    }

    IEnumerator AnimateSparkle(RectTransform rt, Image img)
    {
        Vector2 start = rt.anchoredPosition;

        Vector2 end = start + new Vector2(
            Random.Range(-200f, 200f),
            Random.Range(-1200f, -1600f)
        );

        float time = 0;
        float duration = Random.Range(3f, 5f);

        while (time < duration)
        {
            time += Time.deltaTime;
            float t = time / duration;

            rt.anchoredPosition = Vector2.Lerp(start, end, t);

            rt.Rotate(0, 0, 150 * Time.deltaTime);

            img.color = new Color(1, 1, 1, 1 - t);

            yield return null;
        }

        Destroy(rt.gameObject);
    }
}

