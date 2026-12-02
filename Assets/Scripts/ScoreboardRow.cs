using TMPro;
using UnityEngine;

public class ScoreboardRow : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI rankText;
    [SerializeField] private TextMeshProUGUI archetypeText;
    [SerializeField] private TextMeshProUGUI placesText;
    [SerializeField] private TextMeshProUGUI scoreText;

    [Header("Colores")]
    [SerializeField] private Color[] podiumColors =
    {
        new Color(1f, 0.84f, 0.29f),     // 1º oro
        new Color(0.85f, 0.85f, 0.85f),  // 2º plata
        new Color(0.88f, 0.54f, 0.24f),  // 3º bronce
    };
    [SerializeField] private Color defaultColor = Color.white;

    public void Setup(int rank, ScoreEntry entry)
    {
        // El nombre sale del catálogo; si el arquetipo ya no existe, se muestra su Id
        string archetypeName = ArchetypeCatalog.TryGet(entry.archetypeId, out ArchetypeInfo info)
            ? info.DisplayName
            : entry.archetypeId;

        rankText.text = $"{rank}º";
        archetypeText.text = archetypeName.ToUpper();
        placesText.text = entry.placesVisited == 1 ? "1 lugar" : $"{entry.placesVisited} lugares";
        scoreText.text = entry.score.ToString("00000");

        Color color = rank <= podiumColors.Length ? podiumColors[rank - 1] : defaultColor;
        rankText.color = color;
        archetypeText.color = color;
        placesText.color = color;
        scoreText.color = color;
    }
}