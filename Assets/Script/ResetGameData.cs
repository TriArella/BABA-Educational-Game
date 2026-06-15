using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System.IO;
using UnityEngine.SceneManagement;

public class ResetGameData : MonoBehaviour
{
    public void ResetData()
    {
        string path = Application.persistentDataPath + "/GameData.csv";

        if (File.Exists(path))
        {
            File.Delete(path);
            Debug.Log("Data berhasil dihapus");
        }

        PlayerPrefs.DeleteKey("UserIndex");
        PlayerPrefs.Save();
        Debug.Log("User index direset");
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }
}
