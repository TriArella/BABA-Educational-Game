using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System.IO;

public class ExportCSV : MonoBehaviour
{
    public void ExportData()
    {
        string sourcePath = Application.persistentDataPath + "/GameData.csv";

        if (!File.Exists(sourcePath))
        {
            Debug.Log("File CSV tidak ditemukan di: " + sourcePath);
            return;
        }

        string documentsPath = System.Environment.GetFolderPath(
            System.Environment.SpecialFolder.MyDocuments);

        string fileName = "GameData_" +
                          System.DateTime.Now.ToString("yyyyMMdd_HHmmss") +
                          ".csv";

        string destinationPath = documentsPath + "/" + fileName;

        File.Copy(sourcePath, destinationPath, true);

        Debug.Log("CSV berhasil diekspor ke: " + destinationPath);

        Application.OpenURL("file://" + documentsPath);
    }
}
