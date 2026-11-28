using System;
using System.Collections.Generic;
using CerdasHitung.Quiz;
using UnityEngine;

namespace CerdasHitung.Core
{
    public interface ISaveStorage
    {
        string LoadRaw();
        void SaveRaw(string json);
        void Clear();
    }

    public sealed class PlayerPrefsSaveStorage : ISaveStorage
    {
        private const string SaveKey = "CerdasHitung_SaveData_v1";

        public string LoadRaw() => PlayerPrefs.GetString(SaveKey, string.Empty);

        public void SaveRaw(string json)
        {
            PlayerPrefs.SetString(SaveKey, json ?? string.Empty);
            PlayerPrefs.Save();
        }

        public void Clear()
        {
            PlayerPrefs.DeleteKey(SaveKey);
            PlayerPrefs.Save();
        }
    }

    [Serializable]
    public sealed class StageRecord
    {
        public string key;
        public int bestStars;
        public int bestScore;
    }

    [Serializable]
    public sealed class SaveProgressData
    {
        public float bgmVolume = 0.75f;
        public float sfxVolume = 0.9f;
        public bool relaxedMode;
        public List<StageRecord> stageRecords = new List<StageRecord>();
    }

    /// <summary>
    /// Handles local JSON persistence for stage stars, high scores, audio volumes, and relaxed timer mode.
    /// </summary>
    public sealed class SaveDataService
    {
        private readonly ISaveStorage _storage;
        private SaveProgressData _cached;

        public SaveDataService(ISaveStorage storage = null)
        {
            _storage = storage ?? new PlayerPrefsSaveStorage();
        }

        public SaveProgressData Load()
        {
            if (_cached != null)
            {
                return _cached;
            }

            string raw = _storage.LoadRaw();
            if (string.IsNullOrWhiteSpace(raw))
            {
                _cached = new SaveProgressData();
                return _cached;
            }

            try
            {
                SaveProgressData parsed = JsonUtility.FromJson<SaveProgressData>(raw);
                if (parsed == null)
                {
                    _cached = new SaveProgressData();
                }
                else
                {
                    parsed.stageRecords ??= new List<StageRecord>();
                    parsed.bgmVolume = Mathf.Clamp01(parsed.bgmVolume);
                    parsed.sfxVolume = Mathf.Clamp01(parsed.sfxVolume);
                    _cached = parsed;
                }
            }
            catch (Exception)
            {
                _cached = new SaveProgressData();
            }

            return _cached;
        }

        public void RecordStageResult(MathOperation op, DifficultyLevel diff, int stars, int score)
        {
            SaveProgressData data = Load();
            string key = BuildKey(op, diff);
            StageRecord record = data.stageRecords.Find(r => r.key == key);
            if (record == null)
            {
                record = new StageRecord { key = key, bestStars = 0, bestScore = 0 };
                data.stageRecords.Add(record);
            }

            int clampedStars = Mathf.Clamp(stars, 0, 3);
            if (clampedStars > record.bestStars)
            {
                record.bestStars = clampedStars;
            }
            if (score > record.bestScore)
            {
                record.bestScore = score;
            }

            Save();
        }

        public int GetBestStars(MathOperation op, DifficultyLevel diff)
        {
            SaveProgressData data = Load();
            string key = BuildKey(op, diff);
            StageRecord record = data.stageRecords.Find(r => r.key == key);
            return record != null ? record.bestStars : 0;
        }

        public int GetBestScore(MathOperation op, DifficultyLevel diff)
        {
            SaveProgressData data = Load();
            string key = BuildKey(op, diff);
            StageRecord record = data.stageRecords.Find(r => r.key == key);
            return record != null ? record.bestScore : 0;
        }

        public int GetTotalStars()
        {
            SaveProgressData data = Load();
            int total = 0;
            foreach (StageRecord record in data.stageRecords)
            {
                total += record.bestStars;
            }
            return total;
        }

        public void SetAudioSettings(float bgmVolume, float sfxVolume)
        {
            SaveProgressData data = Load();
            data.bgmVolume = Mathf.Clamp01(bgmVolume);
            data.sfxVolume = Mathf.Clamp01(sfxVolume);
            Save();
        }

        public void SetRelaxedMode(bool relaxed)
        {
            SaveProgressData data = Load();
            data.relaxedMode = relaxed;
            Save();
        }

        public void ResetProgress()
        {
            SaveProgressData data = Load();
            data.stageRecords.Clear();
            Save();
        }

        private void Save()
        {
            if (_cached == null)
            {
                return;
            }
            _storage.SaveRaw(JsonUtility.ToJson(_cached));
        }

        private static string BuildKey(MathOperation op, DifficultyLevel diff) => $"{op}_{diff}";
    }
}
