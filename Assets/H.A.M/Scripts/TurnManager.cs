using System.Text;
using TMPro;
using UnityEngine;

/// <summary>
/// Optional scene-level UI binder that mirrors GameSessionManager's active player and total scores.
/// </summary>
public class TurnManager : MonoBehaviour
{
    public static TurnManager Instance { get; private set; }

    [Header("Optional Scene UI")]
    [SerializeField] private TMP_Text currentTurnText;
    [SerializeField] private TMP_Text scoresText;

    public int CurrentPlayerIndex => GameSessionManager.Instance.CurrentPlayerIndex;
    public int CurrentPlayerNumber => GameSessionManager.Instance.CurrentPlayerNumber;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
    }

    private void OnEnable()
    {
        GameSessionManager.Instance.OnSessionUpdated += RefreshUI;
    }

    private void Start()
    {
        RefreshUI();
    }

    private void OnDisable()
    {
        if (GameSessionManager.HasInstance)
        {
            GameSessionManager.Instance.OnSessionUpdated -= RefreshUI;
        }
    }

    public void AddScoreForCurrentPlayer(int points)
    {
        GameSessionManager.Instance.AddScoreForCurrentPlayer(points);
    }

    public void AddScore(int playerIndex, int points)
    {
        GameSessionManager.Instance.AddScore(playerIndex, points);
    }

    public void NextTurn()
    {
        if (GameSessionManager.Instance.CurrentPhase == GamePhase.TomatoThrow)
        {
            GameSessionManager.Instance.FinishTomatoThrowRound();
        }
        else if (GameSessionManager.Instance.CurrentPhase == GamePhase.Plinko)
        {
            GameSessionManager.Instance.FinishPlinkoRound();
        }
    }

    private void RefreshUI()
    {
        if (currentTurnText != null)
        {
            currentTurnText.text = $"Player {CurrentPlayerNumber}'s Turn";
        }

        if (scoresText != null)
        {
            StringBuilder sb = new StringBuilder();
            for (int i = 0; i < 4; i++)
            {
                if (i > 0)
                {
                    sb.Append(" | ");
                }

                sb.Append($"P{i + 1}: {GameSessionManager.Instance.GetTotalScore(i)}");
            }

            scoresText.text = sb.ToString();
        }
    }
}
