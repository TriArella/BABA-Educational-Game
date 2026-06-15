using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
using System.IO;

public class AdminStatsManager : MonoBehaviour
{
    public TMP_Text totalUserText;
    public TMP_Text angkaSulitText;
    public TMP_Text tanggalText;
    public Transform content;
    public GameObject rowTemplate;

    void Start()
    {
        string path = Application.persistentDataPath + "/GameData.csv";

        if (!File.Exists(path))
        {
            Debug.Log("GameData.csv tidak ditemukan");
            totalUserText.text = "Total User: 0";
            tanggalText.text = "Tanggal: -";
            return;
        }

        string[] lines = File.ReadAllLines(path);

        int totalUser = 0;
        for (int i = 1; i < lines.Length; i++)
            if (!string.IsNullOrWhiteSpace(lines[i])) totalUser++;

        string tanggalTerakhir = "";

        for (int i = 1; i < lines.Length; i++)
        {
            if (string.IsNullOrWhiteSpace(lines[i])) continue;
            string[] data = lines[i].Split('\t');

            if (data.Length < 4) continue;

            string user = data[0];
            string durasiMain = data[1];
            string durasiBelajar = data[2];

            tanggalTerakhir = data[3];

            GameObject row = Instantiate(rowTemplate, content);
            row.SetActive(true);

            TMP_Text[] texts = row.GetComponentsInChildren<TMP_Text>();

            if (texts.Length >= 3)
            {
                texts[0].text = "User " + user;
                texts[1].text = durasiMain + " detik";
                texts[2].text = durasiBelajar + " detik";

            }

            totalUserText.text = "Total User: " + totalUser;
            tanggalText.text = "Data terakhir : " + tanggalTerakhir;
        }
    }
}