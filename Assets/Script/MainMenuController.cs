using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenuController : MonoBehaviour
{
    public AudioSource voiceSource;
    public AudioClip voiceWelcome;

    public GameObject creditPanel;
    public GameObject dimOverlay;
    
    void Start()
    {
        StartCoroutine(PlayWelcomeVoice());
    }

    void OnDisable()
    {
        StopAllCoroutines();
    }

    
    public void ShowCredit()
    {
        creditPanel.SetActive(true);
        dimOverlay.SetActive(true);
    }

    
    public void CloseCredit()
    {
        creditPanel.SetActive(false);
        dimOverlay.SetActive(false);
    }

  
    public void PlayGame()
    {
        GameSessionLogger.MulaiUserBaru();
        SceneManager.LoadScene("MenuScene");
    }

    // Tombol Exit
    public void QuitGame()
    {
        Application.Quit();
    }

    IEnumerator PlayWelcomeVoice()
    {
        yield return new WaitForSeconds(0.3f);

        if (voiceSource == null || voiceWelcome == null)
        {
            Debug.LogWarning("Voice welcome belum diisi");
            yield break;
        }

        GameObject bgmObj = GameObject.Find("BGM_Manager");
        AudioSource bgm = null;

        if (bgmObj != null)
        {
            bgm = bgmObj.GetComponent<AudioSource>();
        }

        float originalVolume = 1f;

        if (bgm != null)
        {
            originalVolume = bgm.volume;
            bgm.volume = 0.3f;
        }

        voiceSource.clip = voiceWelcome;
        voiceSource.Play();

        yield return new WaitForSeconds(voiceWelcome.length);

        if (bgm != null)
        {
            bgm.volume = originalVolume;
        }
    }
}
