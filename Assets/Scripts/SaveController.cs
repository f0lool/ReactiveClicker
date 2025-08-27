using System.IO;
using UnityEditor.Overlays;
using UnityEngine;

public static class SaveController
{
    private static string _savePath = Application.persistentDataPath + "/save.json";

    public static void SaveGame(SavesData savesData)
    {
        string json = JsonUtility.ToJson(savesData);
        File.WriteAllText(_savePath, json);
    }

    public static SavesData LoadGame()
    {
        if(!File.Exists(_savePath))
        {
            return new SavesData();
        }

        string json = File.ReadAllText(_savePath);
        SavesData savesData = JsonUtility.FromJson<SavesData>(json);

        return savesData;
    }
    public static void DeleteSave()
    {
        if (File.Exists(_savePath))
            File.Delete(_savePath);
    }
}
