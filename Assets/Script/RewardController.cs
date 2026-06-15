using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class RewardController : MonoBehaviour
{
    
    public AudioSource voiceSource;
    public AudioClip voiceReward;

    public AudioSource sfxSource;
    public AudioClip sfxReward;

    public AudioSource bgmSource;

    public float volumeNormal = 1f;
    public float volumeVoice = 0.3f;

    public float delayBeforeVoice = 1.3f; 

    void Start()
    {
        StartCoroutine(PlayRewardFlow());
    }

    IEnumerator PlayRewardFlow()
    {
        
        if (bgmSource == null)
        {
            GameObject bgm = GameObject.Find("BGM_Manager");
            if (bgm != null)
                bgmSource = bgm.GetComponent<AudioSource>();
        }

        
        if (sfxSource != null && sfxReward != null)
            sfxSource.PlayOneShot(sfxReward);

        
        yield return new WaitForSeconds(delayBeforeVoice);

       
        if (bgmSource != null)
            bgmSource.volume = volumeVoice;

        
        if (voiceSource != null && voiceReward != null)
        {
            voiceSource.clip = voiceReward;
            voiceSource.Play();

            yield return new WaitForSeconds(voiceReward.length);
        }
        else
        {
            Debug.LogWarning("Voice reward belum diisi!");
        }

        
        if (bgmSource != null)
            bgmSource.volume = volumeNormal;
    }

    
    public void MainLagi()
    {
        SceneManager.LoadScene("PanduanBermain");
    }

    
    public void KembaliHome()
    {
        SceneManager.LoadScene("MainMenu");
    }
}

