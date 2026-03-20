using System;
using UnityEngine;

public class RecordsService
{
    private const string Key = "best_record";

    private RecordData _bestRecord;

    public void Load()
    {
        if (!PlayerPrefs.HasKey(Key))
        {
            _bestRecord = null;
            return;
        }

        var json = PlayerPrefs.GetString(Key);
        _bestRecord = JsonUtility.FromJson<RecordData>(json);
    }

    public void Save()
    {
        if (_bestRecord == null)
            return;

        var json = JsonUtility.ToJson(_bestRecord);
        PlayerPrefs.SetString(Key, json);
        PlayerPrefs.Save();
    }

    public void AddRecord(int score)
    {
        if (score <= 0)
            return;

        if (_bestRecord == null || score > _bestRecord.Score)
        {
            _bestRecord = new RecordData
            {
                Score = score,
                Date = DateTime.Now.ToString("dd.MM.yyyy HH:mm")
            };

            Save();
        }
    }

    public RecordData GetBestRecord()
    {
        return _bestRecord;
    }

    public void Clear()
    {
        PlayerPrefs.DeleteKey(Key);
        PlayerPrefs.Save();
        _bestRecord = null;
    }
}