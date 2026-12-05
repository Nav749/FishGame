using UnityEngine;
using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Runtime.Serialization.Formatters.Binary;
using Unity.VisualScripting;

[Serializable]
public class SaveData
{
    public int currentLevel = 0;
}
public class FileHandler
{
    public enum SaveType { PlayerPrefs, Binary, Json}
    static public SaveType type = SaveType.PlayerPrefs;

    static string binaryPath = Application.persistentDataPath + "/Manfisher.dat";
    static string jsonPath = Application.persistentDataPath + "/Manfisher.json";

    static bool savePresent = false;
    public static bool SavePresent => savePresent;

    public static void ClearSaveData()
    {
        PlayerPrefs.DeleteKey("currentLevel");

        if (File.Exists(binaryPath))
        {
            File.Delete(binaryPath);
        }

        if (File.Exists(jsonPath))
        {
            File.Delete(jsonPath);
        }
    }

    public static void Save(SaveData saveData)
    {
        switch (type)
        {
            case SaveType.PlayerPrefs:
                PlayerPrefs.SetInt("currentLevel", saveData.currentLevel);
                PlayerPrefs.Save();
                break;
            case SaveType.Binary:
                BinaryFormatter bf = new BinaryFormatter();
                FileStream fs = File.Create(binaryPath);
                bf.Serialize(fs, saveData);
                fs.Close();
                break;
            case SaveType.Json:
                string json = JsonUtility.ToJson(saveData);
                File.WriteAllText(jsonPath, json);
                break;
        }
    }

    public static SaveData Load()
    {
        SaveData saveData = new SaveData();

        switch (type)
        {
            case SaveType.PlayerPrefs:
                if (PlayerPrefs.HasKey("currentLevel"))
                {
                    saveData.currentLevel = PlayerPrefs.GetInt("currentLevel");
                    savePresent = true;
                }
                break;
            case SaveType.Binary:
                if (File.Exists(binaryPath))
                {
                    savePresent = true;
                    BinaryFormatter bf = new BinaryFormatter();
                    FileStream fs = File.Open(binaryPath, FileMode.Open);
                    saveData = (SaveData)bf.Deserialize(fs);
                    fs.Close();
                }
                break;
            case SaveType.Json:
                if (File.Exists(jsonPath))
                {
                    savePresent = true;
                    string json = File.ReadAllText(jsonPath);
                    saveData = JsonUtility.FromJson<SaveData>(json);
                }
                break;
        }

        return saveData;
    }

}
