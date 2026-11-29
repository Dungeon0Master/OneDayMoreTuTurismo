using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class ResultsScreen : MonoBehaviour
{
    [Header("Textos")]
    [SerializeField] private TextMeshProUGUI satisfactionText;
    [SerializeField] private TextMeshProUGUI moneyText;
    [SerializeField] private TextMeshProUGUI placesText;
    [SerializeField] private TextMeshProUGUI totalText;
    [SerializeField] private TextMeshProUGUI rankText;

    [Header("Navegación")]
    [SerializeField] private Button menuButton;
    [SerializeField] private string menuSceneName = "MainMenu";

    private void Start()
    {
        // Si se abre esta escena directo (pruebas), se muestran valores en cero
        GameResult result = GameSession.LastResult
                            ?? ScoreRules.Calculate(GameSession.ArchetypeId, 0, 0, 0);

        satisfactionText.text = result.satisfaction.ToString("00000");
        moneyText.text = $"${result.money}";
        placesText.text = result.placesVisited.ToString();
        totalText.text = result.totalScore.ToString("00000");
        rankText.text = result.rankTitle;

        menuButton.onClick.AddListener(() => SceneManager.LoadScene(menuSceneName));
    }
}