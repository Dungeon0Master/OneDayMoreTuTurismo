using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

public class GameEndController : MonoBehaviour
{
    [Header("Referencias")]
    [SerializeField] private PlayerMoney playerMoney;
    [SerializeField] private PlayerSatisfaction playerSatisfaction;
    [SerializeField] private PlayerController player;

    [Header("Fin de la partida")]
    [Tooltip("Opcional: aviso 'El día ha terminado'")]
    [SerializeField] private GameObject endBanner;
    [SerializeField] private float delayBeforeResults = 2f;
    [SerializeField] private string resultsSceneName = "Results";

    private bool ending;

    private void Start()
    {
        if (endBanner != null)
            endBanner.SetActive(false);
    }

    private void Update()
    {
        // Se consulta cada frame (y no solo el evento del reloj) para cubrir también partidas cargadas
        if (ending) return;
        if (TimeManager.Instance == null || !TimeManager.Instance.IsDayOver) return;

        BeginEnd();
    }

    private void BeginEnd()
    {
        if (ending) return;

        ending = true;
        StartCoroutine(EndSequence());
    }

    private IEnumerator EndSequence()
    {
        player.InputEnabled = false;

        if (endBanner != null)
            endBanner.SetActive(true);

        yield return new WaitForSeconds(delayBeforeResults);

        GameResult result = ScoreRules.Calculate(
            GameSession.ArchetypeId,
            playerSatisfaction.CurrentSatisfaction,
            playerMoney.CurrentMoney,
            Place.CountUsed());

        Scoreboard.Add(result);
        GameSession.SetLastResult(result);

        if (!Application.CanStreamedLevelBeLoaded(resultsSceneName))
        {
            Debug.LogError($"[GameEndController] La escena '{resultsSceneName}' no existe o no está en Build Settings.");
            yield break;
        }

        SceneManager.LoadScene(resultsSceneName);
    }

    [ContextMenu("Test: terminar el día ahora")]
    private void TestEnd()
    {
        BeginEnd();
    }
}