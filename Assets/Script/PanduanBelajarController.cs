using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class PanduanBelajarController : MonoBehaviour
{
    public AudioSource voiceSource;
    public AudioClip voicePanduanBelajar;

    void Start()
    {
        StartCoroutine(PlayVoicePanduanBelajar());
    }

    public void MulaiBelajar()
    {
        SceneManager.LoadScene("BelajarScene");
    }

    public void Kembali()
    {
        SceneManager.LoadScene("MenuScene");
    }

    IEnumerator PlayVoicePanduanBelajar()
    {
        yield return new WaitForSeconds(0.3f);

        if (voiceSource == null || voicePanduanBelajar == null)
        {
            Debug.LogWarning("Voice belum diisi!");
            yield break;
        }


        AudioSource bgm = GameObject.Find("BGM_Manager")?.GetComponent<AudioSource>();

        float originalVolume = 1f;

        if (bgm != null)
        {
            originalVolume = bgm.volume;
            bgm.volume = 0.3f;
        }

        voiceSource.clip = voicePanduanBelajar;
        voiceSource.Play();

        yield return new WaitForSeconds(voicePanduanBelajar.length);

        if (bgm != null)
        {
            bgm.volume = originalVolume;
        }
    }
}
