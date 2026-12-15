
using UnityEngine;
using System.Collections.Generic;

public sealed class SaveDataManager
{
    private static SaveDataManager _instance;

    public static SaveDataManager Instance
    {
        get
        {
            return _instance ??= new SaveDataManager();
        }
    }

    // 外部からのインスタンス生成を禁止
    private SaveDataManager() { }

    // -------------------------
    // Primitive Types
    // -------------------------

    public void SetInt(string key, int value)
    {
        PlayerPrefs.SetInt(key, value);
    }

    public void AddInt(string key, int add = 1, int defaultValue = 0)
    {
        int current = GetInt(key, defaultValue);
        current += add;
        SetInt(key, current);
    }

    public int GetInt(string key, int defaultValue = 0)
    {
        return PlayerPrefs.GetInt(key, defaultValue);
    }

    public void SetFloat(string key, float value)
    {
        PlayerPrefs.SetFloat(key, value);
    }

    public float GetFloat(string key, float defaultValue = 0f)
    {
        return PlayerPrefs.GetFloat(key, defaultValue);
    }

    public void SetString(string key, string value)
    {
        PlayerPrefs.SetString(key, value);
    }

    public string GetString(string key, string defaultValue = "")
    {
        return PlayerPrefs.GetString(key, defaultValue);
    }
    // -------------------------
    // 特殊
    // -------------------------

    public void GameClear(List<CharacterData> party,Difficulty difficulty)
    {
        party.ForEach(c => AddInt($"clearCount_{c.fileName}_{difficulty}"));
    }

    public int GetClearCount(CharacterData chara,Difficulty difficulty)
    {
        return GetInt($"clearCount_{chara.fileName}_{difficulty}");
    }

    // -------------------------
    // Complex Types (JSON)
    // -------------------------

    public void SetData<T>(string key, T data)
    {
        string json = JsonUtility.ToJson(data);
        PlayerPrefs.SetString(key, json);
    }

    public T GetData<T>(string key, T defaultValue = default)
    {
        if (!PlayerPrefs.HasKey(key))
            return defaultValue;

        try
        {
            string json = PlayerPrefs.GetString(key);
            return JsonUtility.FromJson<T>(json);
        }
        catch (System.Exception e)
        {
            Debug.LogError($"Failed to load save data: {key}\n{e}");
            return defaultValue;
        }
    }

    // -------------------------
    // Utility
    // -------------------------

    public bool HasKey(string key)
    {
        return PlayerPrefs.HasKey(key);
    }

    public void DeleteKey(string key)
    {
        PlayerPrefs.DeleteKey(key);
    }

    public void DeleteAll()
    {
        PlayerPrefs.DeleteAll();
    }

    public void Save()
    {
        PlayerPrefs.Save();
    }
}
