using UnityEngine;
using UnityEngine.SceneManagement;

public class MenuGameController : MonoBehaviour
{
    public void GoToPetunjuk()
    {
        SceneManager.LoadScene("PetunjukGame");
    }
}