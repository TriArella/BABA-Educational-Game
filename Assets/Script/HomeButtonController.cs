using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class HomeButtonController : MonoBehaviour
{
    // Tombol Home
    public void KeHalamanHome()
    {
        SceneManager.LoadScene("MainMenu");
    }
}
