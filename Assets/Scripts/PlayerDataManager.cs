using System;
using System.IO;
using UnityEngine;

public class PlayerDataManager : MonoBehaviour
{
    public static PlayerDataManager Instance;
    public string playerName;    
    public int playerBestScore;

    private string savePath = "/PlayerData.json";

    private void Awake()
    {
        if (Instance != null)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    [Serializable]
    class SaveData
    {
        public string _playerName;
        public int _playerBestScore;
    }

    public void SavePlayerData()
    {
        SaveData data = new SaveData();
        data._playerName = playerName;
        data._playerBestScore = playerBestScore;

        string json = JsonUtility.ToJson(data);

        File.WriteAllText(Application.persistentDataPath + savePath, json);
    }

    public void LoadPlayerData()
    {
        if(File.Exists(Application.persistentDataPath + savePath))
        {
            string json = File.ReadAllText(Application.persistentDataPath + savePath);
            SaveData data = JsonUtility.FromJson<SaveData>(json);

            playerName = data._playerName;
            playerBestScore = data._playerBestScore;
        }
    }
}
