using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PopupManager : MonoBehaviour
{
    public PopupAnimator popupBenar;
    public PopupAnimator popupSalah;
    public GameObject dimOverlay;

    private bool isShowing = false;

    public void ShowBenar()
    {
        if (isShowing) return;
        isShowing = true;
        dimOverlay.SetActive(true);
        popupSalah.HideInstant();
        popupBenar.ShowSmooth();
    }

    public void ShowSalah()
    {
        if (isShowing) return;
        isShowing = true;
        dimOverlay.SetActive(true);
        popupBenar.HideInstant();
        popupSalah.ShowSmooth();

        
    }

    public void HideAll()
    {
        
        popupBenar.HideInstant();
        popupSalah.HideInstant();
        dimOverlay.SetActive(false);
        isShowing = false;
    }
}
