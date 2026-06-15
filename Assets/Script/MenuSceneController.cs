using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class MenuSceneController : MonoBehaviour
{
    public void GoToBermain()
    {
        SceneManager.LoadScene("SceneBermain");
    }

    public void GoToBelajar()
    {
        SceneManager.LoadScene("SceneBelajar");
    }
    public void BackToMainMenu()
    {
        SceneManager.LoadScene("MainMenu");
    }
}
