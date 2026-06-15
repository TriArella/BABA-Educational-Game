using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class VolumeController : MonoBehaviour
{

    public GameObject volumePanel;
    public GameObject dimOverlay;
    public Slider volumeSlider;
    

    void Start()
    {
        
        volumeSlider.value = AudioListener.volume;
    }


    
    public void OpenVolumePanel()
    {
        volumePanel.SetActive(true);
        dimOverlay.SetActive(true);
    }

    
    public void CloseVolumePanel()
    {
        volumePanel.SetActive(false);
        dimOverlay.SetActive(false);
    }

    
    public void ChangeVolume(float value)
    {
        AudioListener.volume = value;
        
    }

}
