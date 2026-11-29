using System;
using System.Collections.Generic;
using System.IO;
using UnityEngine;

[Serializable]
public class ScoreEntry
{
    public string archetypeId;
    public int placesVisited;
    public int score;
    public string dateUtc;
}

// Guarda las últimas partidas terminadas, la más reciente primero.
public static class Scoreboard
{
    public const int MaxEntries = 10;

    [Serializable]
    private class Data
    {
        public List<ScoreEntry> entries = new List<ScoreEntry>();
    }

    private static string FilePath
    {
        get { return Path.Combine(Application.persistentDataPath, "scoreboard.json"); }
    }

    public static List<ScoreEntry> GetEntries()
    {
        return Load().entries;
    }

    public static bool Add(GameResult result)
    {
        Data data = Load();

        data.entries.Insert(0, new ScoreEntry
        {
            archetypeId = result.archetypeId,
            placesVisited = result.placesVisited,
            score = result.totalScore,
            dateUtc = DateTime.UtcNow.ToString("o"),
        });

        // Solo se conservan las últimas partidas
        if (data.entries.Count > MaxEntries)
            data.entries.RemoveRange(MaxEntries, data.entries.Count - MaxEntries);

        return SafeFile.Write(FilePath, JsonUtility.ToJson(data));
    }

    public static void Clear()
    {
        SafeFile.Delete(FilePath);
    }

    private static Data Load()
    {
        string payload = SafeFile.Read(FilePath);
        if (string.IsNullOrEmpty(payload)) return new Data();

        try
        {
            Data data = JsonUtility.FromJson<Data>(payload);
            return data != null && data.entries != null ? data : new Data();
        }
        catch (Exception)
        {
            return new Data();
        }
    }
}