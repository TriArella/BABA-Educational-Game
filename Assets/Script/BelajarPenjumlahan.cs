using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using Leap;
using System.Linq;

public class BelajarPenjumlahan : MonoBehaviour
{
    public GameObject prefabObjek;
    public Transform containerKiri;
    public Transform containerKanan;
    public Sprite[] daftarObjek;
    public PopupManager popupManager;
    public LeapServiceProvider leapServiceProvider;

    public AudioSource audioSource;
    public AudioSource backsoundSource;
    public AudioSource sfxSource;

    public AudioClip voiceInstruksi;
    public AudioClip voiceBenar;
    public AudioClip voiceSalah;
    public AudioClip sfxBenar;
    public AudioClip sfxSalah;

    public float volumeNormal = 0.5f;
    public float volumeVoice = 0.05f;

    private bool isVoicePlaying = false;
    private bool isCalibrationDone = false; // Tunggu kalibrasi dulu

    private int angkaKiri;
    private int angkaKanan;
    private int jawabanBenar;

    private int soalKe = 0;
    private int totalSoal = 5;
    private bool popup = false;

    int lastFingerCount = 0;
    float stableTimer = 0f;
    float requiredStableTime = 0.8f;    // Dinaikkan dari 0.4f

    Queue<int> fingerHistory = new Queue<int>();
    int historySize = 20;               // Dinaikkan dari 15

    List<Sprite> objekSoal = new List<Sprite>();
    List<int> tipeSoal = new List<int>();

    void Start()
    {
        SiapkanSoal();
        GenerateSoal();
        GameSessionLogger.MulaiBelajar();

        CalibrationManager.OnCalibrationComplete += OnCalibrationDone;

        if (CalibrationManager.IsCalibrated)
            OnCalibrationDone();

        if (backsoundSource == null)
        {
            GameObject bgm = GameObject.Find("BGM_Manager");
            if (bgm != null)
                backsoundSource = bgm.GetComponent<AudioSource>();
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
        if (leapServiceProvider == null) return;

        int rawFinger = HitungJari();

        if (rawFinger == 0)
        {
            stableTimer = 0f;
            lastFingerCount = 0;
            return;
        }

        int normalized = NormalizeFingerCount(rawFinger);
        int jumlahJari = GetStableFingerCount(normalized);

        if (jumlahJari == lastFingerCount)
            stableTimer += Time.deltaTime;
        else
            stableTimer = 0f;

        lastFingerCount = jumlahJari;

        if (jumlahJari <= 0) return;

        if (stableTimer >= requiredStableTime)
        {
            stableTimer = 0f;

            bool isCorrect = jumlahJari == jawabanBenar ||
                             Mathf.Abs(jumlahJari - jawabanBenar) == 1;

            if (isCorrect || jumlahJari != 0)
            {
                popup = true;
                StartCoroutine(CekRoutine(jumlahJari));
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

    int HitungJari()
    {
        Frame frame = leapServiceProvider.CurrentFrame;
        var hands = frame.Hands;
        if (hands.Count == 0) return 0;

        int total = 0;
        foreach (var hand in hands)
            foreach (var finger in hand.fingers)
                if (finger.IsExtended)
                    total++;

        return Mathf.Clamp(total, 0, 10);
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


    void Shuffle<T>(List<T> list)
    {
        for (int i = 0; i < list.Count; i++)
        {
            int rand = Random.Range(i, list.Count);
            T temp = list[i];
            list[i] = list[rand];
            list[rand] = temp;
        }
    }

    void SiapkanSoal()
    {
        List<Sprite> temp = new List<Sprite>(daftarObjek);
        Shuffle(temp);

        objekSoal.Clear();
        for (int i = 0; i < totalSoal; i++)
            objekSoal.Add(temp[i]);

        tipeSoal.Clear();
        int jumlahKecil = Mathf.RoundToInt(totalSoal * 0.6f);
        int jumlahBesar = totalSoal - jumlahKecil;

        for (int i = 0; i < jumlahKecil; i++) tipeSoal.Add(0);
        for (int i = 0; i < jumlahBesar; i++) tipeSoal.Add(1);

        Shuffle(tipeSoal);
    }

    void GenerateSoal()
    {
        ClearContainer();
        int tipe = tipeSoal[soalKe];
        fingerHistory.Clear();
        stableTimer = 0f;
        lastFingerCount = 0;

        int total = tipe == 0 ? Random.Range(3, 7) : Random.Range(7, 11);
        bool valid = false;

        while (!valid)
        {
            angkaKiri = Random.Range(1, total);
            angkaKanan = total - angkaKiri;
            if (Mathf.Abs(angkaKiri - angkaKanan) <= 3) valid = true;
        }

        jawabanBenar = total;
        Sprite objekDipakai = objekSoal[soalKe];
        SpawnObjek(containerKiri, angkaKiri, objekDipakai);
        SpawnObjek(containerKanan, angkaKanan, objekDipakai);
    }

    void SpawnObjek(Transform container, int jumlah, Sprite sprite)
    {
        for (int i = 0; i < jumlah; i++)
        {
            GameObject obj = Instantiate(prefabObjek, container);
            obj.GetComponent<UnityEngine.UI.Image>().sprite = sprite;
        }
    }

    void ClearContainer()
    {
        foreach (Transform child in containerKiri) Destroy(child.gameObject);
        foreach (Transform child in containerKanan) Destroy(child.gameObject);
    }

    void PlaySFX(AudioClip clip)
    {
        if (sfxSource == null || clip == null) return;
        sfxSource.Stop();
        sfxSource.clip = clip;
        sfxSource.Play();
    }

    IEnumerator CekRoutine(int jawabanAnak)
    {
        popup = true;

        bool isCorrect = jawabanAnak == jawabanBenar ||
                         Mathf.Abs(jawabanAnak - jawabanBenar) == 1;

        if (isCorrect)
        {
            popupManager.ShowBenar();
            PlaySFX(sfxBenar);
            yield return StartCoroutine(PlayVoice(voiceBenar));
            popupManager.HideAll();

            soalKe++;
            if (soalKe >= totalSoal)
            {
                GameSessionLogger.SelesaiBelajar();
                SceneManager.LoadScene("Reward Belajar Scene");
                yield break;
            }
            GenerateSoal();
            StartCoroutine(PlayVoice(voiceInstruksi));
        }
        else
        {
            popupManager.ShowSalah();
            PlaySFX(sfxSalah);
            yield return StartCoroutine(PlayVoice(voiceSalah));
            popupManager.HideAll();
        }

        popup = false;
        stableTimer = 0f;
        lastFingerCount = 0;
        fingerHistory.Clear();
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

    IEnumerator PlayVoice(AudioClip clip)
    {
        if (audioSource == null || clip == null)
        {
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
}