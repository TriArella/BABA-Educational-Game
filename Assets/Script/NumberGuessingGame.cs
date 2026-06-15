using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using TMPro;
using Leap;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class NumberGuessingGame : MonoBehaviour
{
    int lastFingerCount = 0;
    float stableTimer = 0f;
    float requiredStableTime = 0.8f;

    Queue<int> fingerHistory = new Queue<int>();
    int historySize = 20;

    public TMP_Text angkaText;
    public LeapServiceProvider leapServiceProvider;

    public Sprite[] backgroundSprites;
    public UnityEngine.UI.Image backgroundImage;

    public Sprite[] angkaSprite;
    public UnityEngine.UI.Image angkaImage;

    public PopupManager popupManager;

    public AudioSource audioSource;
    public AudioSource backsoundSource;
    public AudioSource sfxSource;
    public float volumeNormal = 1f;
    public float volumeVoice = 0.3f;

    public AudioClip voiceInstruksi;
    public AudioClip voiceBenar;
    public AudioClip voiceSalah;
    public AudioClip sfxBenar;
    public AudioClip sfxSalah;

    private bool isVoicePlaying = false;
    private bool isCalibrationDone = false;

    private int angkaSekarang = 1;
    private float timer = 0f;

    private int lastDetected = 0;
    private float stableTime = 0f;


    private bool popup = false;
    private bool tungguLepasTangan = false;


    void Start()
    {
        GameSessionLogger.MulaiGame();
        UpdateUI();

        CalibrationManager.OnCalibrationComplete += OnCalibrationDone;

        if (CalibrationManager.IsCalibrated)
            OnCalibrationDone();

        if (backsoundSource == null)
        {
            GameObject bgm = GameObject.Find("BGM_Manager");
            if (bgm != null)
            {
                backsoundSource = bgm.GetComponent<AudioSource>();
            }
        }
    }
    void OnDestroy()
    {
        CalibrationManager.OnCalibrationComplete -= OnCalibrationDone;
    }

    void OnCalibrationDone()
    {
        isCalibrationDone = true;
        StartCoroutine(PlayVoice(voiceInstruksi));
    }

    void Update()
    {
        if (!isCalibrationDone) return;
        if (popup || isVoicePlaying) return;

        int detectedRaw = GetFingerCount();
        int detectedNormalized = NormalizeFingerCount(detectedRaw);
        int detected = GetStableFingerCount(detectedNormalized);

        if (detected == lastFingerCount)
            stableTimer += Time.deltaTime;
        else
            stableTimer = 0f;

        lastFingerCount = detected;

        if (stableTimer >= requiredStableTime)
        {
            stableTimer = 0f;

            bool isCorrect = detected == angkaSekarang ||
                 Mathf.Abs(detected - angkaSekarang) == 1;

            if (isCorrect && detected != 0)
            {
                popup = true;
                StartCoroutine(BenarRoutine());
            }
            else if (detected != 0)
            {
                popup = true;
                StartCoroutine(SalahRoutine());
            }
        }
    }

    int NormalizeFingerCount(int raw)
    {
        if (!CalibrationManager.IsCalibrated) return raw;
        int maxDetected = CalibrationManager.CalibratedMaxFingers;
        if (maxDetected == 10 || maxDetected == 0) return raw;

        float ratio = 10f / maxDetected;
        int normalized = Mathf.RoundToInt(raw * ratio);
        return Mathf.Clamp(normalized, 0, 10);
    }

    int GetFingerCount()
    {
        Frame frame = leapServiceProvider.CurrentFrame;
        List<Hand> hands = frame.Hands;

        if (hands.Count == 0) return 0;

        int totalFingers = 0;

        foreach (Hand hand in hands)
        {
            foreach (Finger finger in hand.fingers)
            {
                if (finger.IsExtended)
                    totalFingers++;
            }
        }

        return Mathf.Clamp(totalFingers, 0, 10);
    }

    int GetStableFingerCount(int newValue)
    {
        fingerHistory.Enqueue(newValue);

        if (fingerHistory.Count > historySize)
            fingerHistory.Dequeue();

        var groups = fingerHistory
            .GroupBy(v => v)
            .OrderByDescending(g => g.Count())
            .First();

        int majorityValue = groups.Key;
        int majorityCount = groups.Count();

        if (majorityCount >= Mathf.CeilToInt(historySize * 0.6f))
            return majorityValue;
        else
            return lastFingerCount;
    }

    void PlaySFX(AudioClip clip)
    {
        if (sfxSource == null || clip == null) return;

        sfxSource.Stop();
        sfxSource.clip = clip;
        sfxSource.Play();
    }


    IEnumerator BenarRoutine()
    {
        popupManager.ShowBenar();
        PlaySFX(sfxBenar);
        yield return StartCoroutine(PlayVoice(voiceBenar));
        popupManager.HideAll();

        angkaSekarang++;

        if (angkaSekarang > backgroundSprites.Length)
        {
            GameSessionLogger.SelesaiGame();
            yield return new WaitForSeconds(0.4f);
            SceneManager.LoadScene("Reward Scene");
            yield break;
        }

        UpdateUI();
        StartCoroutine(PlayVoice(voiceInstruksi));
        timer = 0f;

        stableTimer = 0f;
        lastFingerCount = 0;
        popup = false;
    }



    IEnumerator SalahRoutine()
    {

        popupManager.ShowSalah();
        PlaySFX(sfxSalah);
        yield return StartCoroutine(PlayVoice(voiceSalah));

        popupManager.HideAll();

        stableTime = 0f;
        lastFingerCount = 0;
        popup = false;
    }

    IEnumerator PlayVoice(AudioClip clip)
    {
        if (audioSource == null || clip == null)
        {
            Debug.LogWarning("AudioSource atau Clip kosong");
            isVoicePlaying = false;
            yield break;
        }

        isVoicePlaying = true;

        if (backsoundSource != null)
            yield return StartCoroutine(FadeVolume(backsoundSource, volumeVoice, 0.25f));

        audioSource.Stop();
        audioSource.clip = clip;
        audioSource.Play();

        yield return new WaitForSeconds(clip.length);

        if (backsoundSource != null)
            yield return StartCoroutine(FadeVolume(backsoundSource, volumeNormal, 0.7f));

        isVoicePlaying = false;
    }

    IEnumerator FadeVolume(AudioSource source, float target, float duration)
    {
        float start = source.volume;
        float time = 0f;

        while (time < duration)
        {
            time += Time.deltaTime;
            source.volume = Mathf.Lerp(start, target, time / duration);
            yield return null;
        }
        source.volume = target;
    }


    void UpdateUI()
    {

        if (backgroundSprites != null && backgroundSprites.Length >= angkaSekarang)
        {
            backgroundImage.sprite = backgroundSprites[angkaSekarang - 1];
        }


        if (angkaSprite != null && angkaSprite.Length >= angkaSekarang)
        {
            angkaImage.sprite = angkaSprite[angkaSekarang - 1];


            angkaImage.preserveAspect = true;


            angkaImage.rectTransform.sizeDelta = new Vector2(350, 400);


            switch (angkaSekarang)
            {
                case 1:
                    angkaImage.rectTransform.sizeDelta = new Vector2(420, 420);
                    break;

                case 2:
                    angkaImage.rectTransform.sizeDelta = new Vector2(380, 420);
                    break;

                case 3:
                    angkaImage.rectTransform.sizeDelta = new Vector2(370, 420);
                    break;

                case 4:
                    angkaImage.rectTransform.sizeDelta = new Vector2(390, 420);
                    break;

                case 5:
                    angkaImage.rectTransform.sizeDelta = new Vector2(400, 420);
                    break;

                case 6:
                    angkaImage.rectTransform.sizeDelta = new Vector2(390, 420);
                    break;

                case 7:
                    angkaImage.rectTransform.sizeDelta = new Vector2(380, 420);
                    break;

                case 8:
                    angkaImage.rectTransform.sizeDelta = new Vector2(410, 420);
                    break;

                case 9:
                    angkaImage.rectTransform.sizeDelta = new Vector2(400, 420);
                    break;

                case 10:
                    angkaImage.rectTransform.sizeDelta = new Vector2(500, 350);
                    break;
            }
        }

    }
}
