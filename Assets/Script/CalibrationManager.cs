using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using Leap;

public class CalibrationManager : MonoBehaviour
{
    public LeapServiceProvider leapServiceProvider;

    public GameObject calibrationPanel;
    public TMP_Text instructionText;
    public Image progressBar;

    public AudioSource audioSource;
    public AudioClip voiceCountdown;
    public AudioClip voiceOpenHand;
    public AudioClip voiceDone;

    public AudioSource backsoundSource;
    public float volumeVoice = 0.1f;
    public float volumeNormal = 1f;

    public float calibrationDuration = 2f;
    public float countdownDuration = 2f;

    public UnityEngine.UI.Image fadePanel;
    public float fadeDuration = 0.5f;

    public static int CalibratedMaxFingers { get; private set; } = 10;
    public static bool IsCalibrated { get; private set; } = false;
    public static System.Action OnCalibrationComplete;
   
    void Start()
    {
        CalibratedMaxFingers = 10;
        IsCalibrated = false;
        calibrationPanel.SetActive(true);
        StartCoroutine(CalibrationRoutine());
    }

    IEnumerator CalibrationRoutine()
    {
        yield return StartCoroutine(FadeOut());
        
        progressBar.fillAmount = 0f;
        instructionText.text = "Angkat tanganmu!";

        StartCoroutine(PlayVoice(voiceCountdown));

        float countdown = countdownDuration;
        while (countdown > 0f)
        {
            instructionText.text = $"Angkat tanganmu\ndi atas alat ini ya!";
            progressBar.fillAmount = 1f - (countdown / countdownDuration);
            countdown -= Time.deltaTime;
            yield return null;
        }

        instructionText.text = "Sekarang buka semua jarimu !";
        progressBar.fillAmount = 0f;

        StartCoroutine(PlayVoice(voiceOpenHand));

        List<int> samples = new List<int>();
        float elapsed = 0f;

        while (elapsed < calibrationDuration)
        {
            int fingerCount = GetFingerCount();
            if (fingerCount > 0)
                samples.Add(fingerCount);

            progressBar.fillAmount = elapsed / calibrationDuration;
            elapsed += Time.deltaTime;
            yield return null;
        }

        progressBar.fillAmount = 1f;

        if (samples.Count > 0)
        {
            CalibratedMaxFingers = samples
                .GroupBy(v => v)
                .OrderByDescending(g => g.Count())
                .ThenByDescending(g => g.Key)
                .First().Key;
        }
        else
        {
            CalibratedMaxFingers = 10;
        }

        IsCalibrated = true;
        Debug.Log($"Kalibrasi selesai. Max jari: {CalibratedMaxFingers}");

        instructionText.text = "Ayo bermain!";
        yield return StartCoroutine(PlayVoice(voiceDone));

        yield return StartCoroutine(FadeIn());

        calibrationPanel.SetActive(false);
        yield return StartCoroutine(FadeOut());
        OnCalibrationComplete?.Invoke();
    }

    int GetFingerCount()
    {
        Frame frame = leapServiceProvider.CurrentFrame;
        if (frame == null || frame.Hands.Count == 0) return 0;

        int total = 0;
        foreach (Hand hand in frame.Hands)
            foreach (Finger finger in hand.fingers)
                if (finger.IsExtended)
                    total++;

        return Mathf.Clamp(total, 0, 10);
    }

    IEnumerator PlayVoice(AudioClip clip)
    {
        if (audioSource == null || clip == null) yield break;
        if (backsoundSource != null)
            backsoundSource.volume = volumeVoice;

        audioSource.Stop();
        audioSource.clip = clip;
        audioSource.Play();
        yield return new WaitForSeconds(clip.length);

        if (backsoundSource != null)
            backsoundSource.volume = volumeNormal;
    }

    IEnumerator FadeOut()
    {
        if (fadePanel == null) yield break;

        Color c = fadePanel.color;
        c.a = 1f;
        fadePanel.color = c;
        fadePanel.gameObject.SetActive(true);

        float elapsed = 0f;
        while (elapsed < fadeDuration)
        {
            elapsed += Time.deltaTime;
            c.a = Mathf.Lerp(1f, 0f, elapsed / fadeDuration);
            fadePanel.color = c;
            yield return null;
        }

        c.a = 0f;
        fadePanel.color = c;
        fadePanel.gameObject.SetActive(false);
    }

    IEnumerator FadeIn()
    {
        if (fadePanel == null) yield break;

        Color c = fadePanel.color;
        c.a = 0f;
        fadePanel.color = c;
        fadePanel.gameObject.SetActive(true);

        float elapsed = 0f;
        while (elapsed < fadeDuration)
        {
            elapsed += Time.deltaTime;
            c.a = Mathf.Lerp(0f, 1f, elapsed / fadeDuration);
            fadePanel.color = c;
            yield return null;
        }

        c.a = 1f;
        fadePanel.color = c;
    }
}
