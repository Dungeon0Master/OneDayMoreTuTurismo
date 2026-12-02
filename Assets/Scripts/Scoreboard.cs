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

// Guarda las mejores partidas terminadas, de mayor a menor puntaje.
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

    // Devuelve el puesto que ocupó la partida (1 = la mejor) o 0 si no entró entre las mejores o no se pudo guardar
    public static int Add(GameResult result)
    {
        Data data = Load();

        ScoreEntry entry = new ScoreEntry
        {
            archetypeId = result.archetypeId,
            placesVisited = result.placesVisited,
            score = result.totalScore,
            dateUtc = DateTime.UtcNow.ToString("o"),
        };

        data.entries.Add(entry);
        SortBestFirst(data.entries);

        // Solo se conservan las mejores partidas
        if (data.entries.Count > MaxEntries)
            data.entries.RemoveRange(MaxEntries, data.entries.Count - MaxEntries);

        if (!SafeFile.Write(FilePath, JsonUtility.ToJson(data)))
            return 0;

        return data.entries.IndexOf(entry) + 1;
    }

    public static void Clear()
    {
        SafeFile.Delete(FilePath);
    }

    // Mayor puntaje primero; en un empate queda arriba la partida más antigua
    private static void SortBestFirst(List<ScoreEntry> entries)
    {
        entries.Sort((a, b) =>
        {
            int byScore = b.score.CompareTo(a.score);
            return byScore != 0 ? byScore : string.CompareOrdinal(a.dateUtc, b.dateUtc);
        });
    }

    private static Data Load()
    {
        string payload = SafeFile.Read(FilePath);
        if (string.IsNullOrEmpty(payload)) return new Data();

        try
        {
            Data data = JsonUtility.FromJson<Data>(payload);
            if (data == null || data.entries == null) return new Data();

            // También ordena los marcadores guardados antes de este cambio
            SortBestFirst(data.entries);
            return data;
        }
        catch (Exception)
        {
            return new Data();
        }
    }
}