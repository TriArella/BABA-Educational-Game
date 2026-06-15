using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class PanduanBermainController : MonoBehaviour
{
    public AudioSource voiceSource;
    public AudioClip voicePanduan;

    void Start()
    {
        StartCoroutine(PlayVoicePanduan());
    }

    public void MulaiGame()
    {
        SceneManager.LoadScene("GameScene");
    }

    public void Kembali()
    {
        SceneManager.LoadScene("MenuScene");
    }

    IEnumerator PlayVoicePanduan()
    {
        yield return new WaitForSeconds(0.3f);

        if (voiceSource == null || voicePanduan == null)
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

        voiceSource.clip = voicePanduan;
        voiceSource.Play();

        yield return new WaitForSeconds(voicePanduan.length);

        if (bgm != null)
        {
            bgm.volume = originalVolume;
        }
    }
}
