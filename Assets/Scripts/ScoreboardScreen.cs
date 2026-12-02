using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class ScoreboardScreen : MonoBehaviour
{
    [SerializeField] private MenuNavigator navigator;

    [Header("Lista")]
    [SerializeField] private Transform entriesContainer;
    [SerializeField] private ScoreboardRow rowPrefab;
    [SerializeField] private GameObject emptyText;

    [Header("Botones")]
    [SerializeField] private Button backButton;

    private readonly List<GameObject> spawnedRows = new List<GameObject>();

    private void Awake()
    {
        backButton.onClick.AddListener(navigator.Back);
    }

    private void OnEnable()
    {
        Refresh();
    }

    private void Refresh()
    {
        foreach (GameObject row in spawnedRows)
        {
            row.SetActive(false);   // sale del layout de inmediato
            Destroy(row);
        }
        spawnedRows.Clear();

        List<ScoreEntry> entries = Scoreboard.GetEntries();
        emptyText.SetActive(entries.Count == 0);

            for (int i = 0; i < entries.Count; i++)
            {
                ScoreboardRow row = Instantiate(rowPrefab, entriesContainer);
                row.Setup(i + 1, entries[i]);
                spawnedRows.Add(row.gameObject);
            }
    }

    // ---------- Pruebas desde el Inspector (⋮ del componente) ----------

    [ContextMenu("Test: agregar partida falsa")]
    private void TestAddFake()
    {
        Scoreboard.Add(ScoreRules.Calculate(
            GameSession.ArchetypeId,
            Random.Range(0, 3000),
            Random.Range(0, 200),
            Random.Range(0, 20)));

        Refresh();
    }

    [ContextMenu("Test: borrar marcadores")]
    private void TestClear()
    {
        Scoreboard.Clear();
        Refresh();
    }
}