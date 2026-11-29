using System;

[Serializable]
public class GameResult
{
    public string archetypeId;
    public int satisfaction;
    public int money;
    public int placesVisited;
    public int moneyPoints;
    public int placesPoints;
    public int totalScore;
    public string rankTitle;
}

// Reglas del puntaje final. Aquí se ajustan los multiplicadores y los rangos.
public static class ScoreRules
{
    public const int PointsPerMoney = 10;   // cada $1 restante vale 10 puntos
    public const int PointsPerPlace = 2;    // cada lugar visitado vale 2 puntos

    private class Rank
    {
        public int MinScore;
        public string Title;
    }

    // De mayor a menor puntaje mínimo. Valores de prueba: ajústalos al balancear.
    private static readonly Rank[] ranks =
    {
        new Rank { MinScore = 3500, Title = "Día inolvidable" },
        new Rank { MinScore = 2000, Title = "Gran día" },
        new Rank { MinScore = 1000, Title = "Buen día" },
        new Rank { MinScore = 0,    Title = "Día por mejorar" },
    };

    public static GameResult Calculate(string archetypeId, int satisfaction, int money, int placesVisited)
    {
        int moneyPoints = Math.Max(0, money) * PointsPerMoney;
        int placesPoints = Math.Max(0, placesVisited) * PointsPerPlace;
        int total = Math.Max(0, satisfaction + moneyPoints + placesPoints);

        return new GameResult
        {
            archetypeId = archetypeId,
            satisfaction = satisfaction,
            money = money,
            placesVisited = placesVisited,
            moneyPoints = moneyPoints,
            placesPoints = placesPoints,
            totalScore = total,
            rankTitle = GetRankTitle(total),
        };
    }

    public static string GetRankTitle(int score)
    {
        foreach (Rank rank in ranks)
        {
            if (score >= rank.MinScore) return rank.Title;
        }
        return ranks[ranks.Length - 1].Title;
    }
}