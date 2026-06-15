using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class ModeMenuController : MonoBehaviour
{
    public AudioSource voiceSource;
    public AudioClip voiceMenu;

    void Start()
    {
        StartCoroutine(PlayVoiceMenu());
    }
    
    public void KePanduanBermain()
    {
        GameSessionLogger.MulaiUserBaru();
        SceneManager.LoadScene("PanduanBermain");
    }

    
    public void KePanduanBelajar()
    {
        GameSessionLogger.MulaiUserBaru();
        SceneManager.LoadScene("PanduanBelajar");
    }

    
    public void KembaliKeHome()
    {
        SceneManager.LoadScene("MainMenu");
    }

    IEnumerator PlayVoiceMenu()
    {
        yield return new WaitForSeconds(0.3f);

        if (voiceSource == null || voiceMenu == null)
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

        voiceSource.clip = voiceMenu;
        voiceSource.Play();

        yield return new WaitForSeconds(voiceMenu.length);

        if (bgm != null)
        {
            bgm.volume = originalVolume;
        }
    }
}
