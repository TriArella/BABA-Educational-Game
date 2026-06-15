using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ExitGame : MonoBehaviour
{
    public void KeluarGame()
    {
        Application.Quit();
        Debug.Log("Game Ditutup"); 
    }
}
