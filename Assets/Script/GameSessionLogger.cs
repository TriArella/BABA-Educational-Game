using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System.IO;
using System;

public class GameSessionLogger : MonoBehaviour
{
    private static float startTime;
    private static float startBelajarTime;
    private static int durasiBermain = 0;
    private static int durasiBelajar = 0;
   

    static string filePath = Application.persistentDataPath + "/GameData.csv";
    

    public static void MulaiGame()
    {
        startTime = Time.time;
        durasiBermain = 0;
        durasiBelajar = 0;
    }

    public static void MulaiBelajar()
    {
        startBelajarTime = Time.time;
    }

    public static void SelesaiGame()
    {
        if (startTime > 0)
            durasiBermain = Mathf.RoundToInt(Time.time - startTime);

        Debug.Log("Bermain selesai. Durasi: " + durasiBermain + "detik. Menunggu belajar selesai");
    }

    public static void SelesaiBelajar()
    {
        if (startBelajarTime > 0)
            durasiBelajar = Mathf.RoundToInt(Time.time - startBelajarTime);

        SimpanKeFile();
    }

    static void SimpanKeFile()
    {
        int userIndex = PlayerPrefs.GetInt("UserIndex", 0) + 1;
        PlayerPrefs.SetInt("UserIndex", userIndex);
        PlayerPrefs.Save();

        string tanggal = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");

        string line = userIndex + "\t" +
                      durasiBermain + "\t" +
                      durasiBelajar + "\t" +
                      tanggal;

        if (!File.Exists(filePath))
            File.WriteAllText(filePath, "User\tDurasi Bermain (detik)\tDurasi Belajar (detik)\tTanggal\n");

        File.AppendAllText(filePath, line + "\n");

        Debug.Log("Data tersimpan: " + line);

        startTime = 0;
        startBelajarTime = 0;
        durasiBermain = 0;
        durasiBelajar = 0;
    }

    public static void MulaiUserBaru()
    {
       
    }
}
