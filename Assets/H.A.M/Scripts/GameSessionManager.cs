using System;
using System.Collections.Generic;
using System.Text;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public enum GamePhase
{
    NotStarted,
    TomatoThrow,
    Plinko,
    Results
}

public class GameSessionManager : MonoBehaviour
{
    private static GameSessionManager instance;

    public static GameSessionManager Instance
    {
        get
        {
            if (instance == null)
            {
                instance = FindFirstObjectByType<GameSessionManager>();
                if (instance == null)
                {
                    GameObject go = new GameObject("GameSessionManager");
                    instance = go.AddComponent<GameSessionManager>();
                }
            }

            return instance;
        }
    }

    public static bool HasInstance => instance != null;

    [Header("Scene Names")]
    [SerializeField] private string playerSelectSceneName = "PlayerSelect";
    [SerializeField] private string tomatoThrowSceneName = "New.Tomato Throw";
    [SerializeField] private string plinkoSceneName = "Plinko";

    [Header("Round Settings")]
    [SerializeField] private float tomatoRoundDuration = 20f;
    [Min(1)]
    [SerializeField] private int plinkoDropsPerRound = 1;

    [Header("Built-in Overlay UI")]
    [SerializeField] private bool showBuiltInOverlay = true;

    public event Action OnSessionUpdated;

    private readonly List<int> turnOrder = new List<int> { 0, 1, 2, 3 };
    private readonly int[] tomatoScores = new int[4];
    private readonly int[] plinkoScores = new int[4];

    private int currentTurnPosition = 0;
    private float tomatoTimeRemaining = 0f;
    private int plinkoDropsRemaining = 0;
    private bool isTransitioningScene = false;

    // Runtime overlay UI references
    private Canvas overlayCanvas;
    private GameObject hudPanel;
    private TextMeshProUGUI hudText;
    private GameObject resultsPanel;
    private TextMeshProUGUI resultsBodyText;
    private TextMeshProUGUI resultsWinnerText;

    public GamePhase CurrentPhase { get; private set; } = GamePhase.NotStarted;
    public float TomatoRoundDuration => tomatoRoundDuration;
    public int PlinkoDropsPerRound => plinkoDropsPerRound;

    public int CurrentPlayerIndex =>
        turnOrder.Count > 0 ? turnOrder[currentTurnPosition] : 0;

    public int CurrentPlayerNumber => CurrentPlayerIndex + 1;

    public int CompletedTurnsCount => currentTurnPosition;
    public int TotalPlayersInSession => turnOrder.Count;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    private static void EnsureGameStartsAtPlayerSelect()
    {
        const string startScene = "PlayerSelect";
        Scene activeScene = SceneManager.GetActiveScene();
        if (!string.Equals(activeScene.name, startScene, StringComparison.OrdinalIgnoreCase)
            && Application.CanStreamedLevelBeLoaded(startScene))
        {
            SceneManager.LoadScene(startScene);
        }
    }

    private void Awake()
    {
        if (instance != null && instance != this)
        {
            Destroy(gameObject);
            return;
        }

        instance = this;
        DontDestroyOnLoad(gameObject);

        SceneManager.sceneLoaded += HandleSceneLoaded;

        if (CurrentPhase == GamePhase.NotStarted)
        {
            SyncPhaseFromActiveScene(SceneManager.GetActiveScene().name);
        }

        if (showBuiltInOverlay)
        {
            EnsureOverlayUI();
            RefreshOverlayUI();
        }
    }

    private void OnDestroy()
    {
        if (instance == this)
        {
            SceneManager.sceneLoaded -= HandleSceneLoaded;
            instance = null;
        }
    }

    public void StartNewSession(int startingPlayerIndex = 0)
    {
        startingPlayerIndex = Mathf.Clamp(startingPlayerIndex, 0, 3);
        List<int> order = new List<int>(4);
        for (int offset = 0; offset < 4; offset++)
        {
            order.Add((startingPlayerIndex + offset) % 4);
        }

        StartNewSession(order);
    }

    public void StartNewSession(List<int> customTurnOrder)
    {
        turnOrder.Clear();

        if (customTurnOrder != null && customTurnOrder.Count > 0)
        {
            foreach (int playerIndex in customTurnOrder)
            {
                if (playerIndex >= 0 && playerIndex < 4 && !turnOrder.Contains(playerIndex))
                {
                    turnOrder.Add(playerIndex);
                }
            }
        }

        if (turnOrder.Count == 0)
        {
            turnOrder.AddRange(new[] { 0, 1, 2, 3 });
        }

        Array.Clear(tomatoScores, 0, tomatoScores.Length);
        Array.Clear(plinkoScores, 0, plinkoScores.Length);

        currentTurnPosition = 0;
        tomatoTimeRemaining = tomatoRoundDuration;
        plinkoDropsRemaining = plinkoDropsPerRound;
        isTransitioningScene = false;
        CurrentPhase = GamePhase.TomatoThrow;

        RefreshOverlayUI();
        OnSessionUpdated?.Invoke();
    }

    public void SetTomatoTimerDisplay(float remainingSeconds)
    {
        tomatoTimeRemaining = Mathf.Max(0f, remainingSeconds);
        RefreshOverlayUI();
    }

    public void SetPlinkoDropsRemaining(int dropsRemaining)
    {
        plinkoDropsRemaining = Mathf.Max(0, dropsRemaining);
        RefreshOverlayUI();
    }

    public void AddScoreForCurrentPlayer(int points)
    {
        AddScore(CurrentPlayerIndex, points);
    }

    public void AddScore(int playerIndex, int points)
    {
        if (playerIndex < 0 || playerIndex >= 4)
        {
            return;
        }

        if (CurrentPhase == GamePhase.Plinko)
        {
            plinkoScores[playerIndex] += points;
        }
        else
        {
            tomatoScores[playerIndex] += points;
        }

        Debug.Log(
            $"Player {playerIndex + 1} scored {points} in {CurrentPhase}. " +
            $"Tomato: {tomatoScores[playerIndex]}, Plinko: {plinkoScores[playerIndex]}, " +
            $"Total: {GetTotalScore(playerIndex)}"
        );

        RefreshOverlayUI();
        OnSessionUpdated?.Invoke();
    }

    public int GetTomatoScore(int playerIndex)
    {
        return IsValidPlayer(playerIndex) ? tomatoScores[playerIndex] : 0;
    }

    public int GetPlinkoScore(int playerIndex)
    {
        return IsValidPlayer(playerIndex) ? plinkoScores[playerIndex] : 0;
    }

    public int GetTotalScore(int playerIndex)
    {
        return GetTomatoScore(playerIndex) + GetPlinkoScore(playerIndex);
    }

    public void FinishTomatoThrowRound()
    {
        if (isTransitioningScene || CurrentPhase == GamePhase.Results)
        {
            return;
        }

        isTransitioningScene = true;
        CurrentPhase = GamePhase.Plinko;
        plinkoDropsRemaining = plinkoDropsPerRound;

        RefreshOverlayUI();
        OnSessionUpdated?.Invoke();

        SceneManager.LoadScene(plinkoSceneName);
    }

    public void FinishPlinkoRound()
    {
        if (isTransitioningScene || CurrentPhase == GamePhase.Results)
        {
            return;
        }

        if (currentTurnPosition + 1 < turnOrder.Count)
        {
            isTransitioningScene = true;
            currentTurnPosition++;
            CurrentPhase = GamePhase.TomatoThrow;
            tomatoTimeRemaining = tomatoRoundDuration;

            RefreshOverlayUI();
            OnSessionUpdated?.Invoke();

            SceneManager.LoadScene(tomatoThrowSceneName);
        }
        else
        {
            CurrentPhase = GamePhase.Results;
            LogFinalScores();
            RefreshOverlayUI();
            OnSessionUpdated?.Invoke();
        }
    }

    public void RestartLoop()
    {
        if (Application.CanStreamedLevelBeLoaded(playerSelectSceneName))
        {
            CurrentPhase = GamePhase.NotStarted;
            isTransitioningScene = false;
            RefreshOverlayUI();
            SceneManager.LoadScene(playerSelectSceneName);
        }
        else
        {
            StartNewSession(0);
            SceneManager.LoadScene(tomatoThrowSceneName);
        }
    }

    public List<int> GetWinners()
    {
        List<int> winners = new List<int>();
        int bestScore = int.MinValue;

        List<int> candidates = turnOrder.Count > 0 ? turnOrder : new List<int> { 0, 1, 2, 3 };

        foreach (int i in candidates)
        {
            int total = GetTotalScore(i);
            if (total > bestScore)
            {
                bestScore = total;
                winners.Clear();
                winners.Add(i);
            }
            else if (total == bestScore)
            {
                winners.Add(i);
            }
        }

        return winners;
    }

    private void HandleSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        isTransitioningScene = false;
        SyncPhaseFromActiveScene(scene.name);
        RefreshOverlayUI();
        OnSessionUpdated?.Invoke();
    }

    private void SyncPhaseFromActiveScene(string sceneName)
    {
        if (string.Equals(sceneName, tomatoThrowSceneName, StringComparison.OrdinalIgnoreCase))
        {
            if (CurrentPhase == GamePhase.NotStarted)
            {
                StartNewSession(0);
            }

            CurrentPhase = GamePhase.TomatoThrow;
            tomatoTimeRemaining = tomatoRoundDuration;
        }
        else if (string.Equals(sceneName, plinkoSceneName, StringComparison.OrdinalIgnoreCase))
        {
            if (CurrentPhase == GamePhase.NotStarted)
            {
                StartNewSession(0);
            }

            CurrentPhase = GamePhase.Plinko;
            plinkoDropsRemaining = plinkoDropsPerRound;
        }
        else if (string.Equals(sceneName, playerSelectSceneName, StringComparison.OrdinalIgnoreCase))
        {
            CurrentPhase = GamePhase.NotStarted;
        }
    }

    private void LogFinalScores()
    {
        StringBuilder sb = new StringBuilder("=== FINAL SCORES ===\n");
        for (int i = 0; i < 4; i++)
        {
            sb.AppendLine(
                $"Player {i + 1}: Tomato = {tomatoScores[i]}, Plinko = {plinkoScores[i]}, Total = {GetTotalScore(i)}"
            );
        }

        Debug.Log(sb.ToString());
    }

    private bool IsValidPlayer(int playerIndex)
    {
        return playerIndex >= 0 && playerIndex < 4;
    }

    private void EnsureOverlayUI()
    {
        if (overlayCanvas != null)
        {
            return;
        }

        GameObject canvasObj = new GameObject("GameSessionOverlayCanvas");
        canvasObj.transform.SetParent(transform, false);

        overlayCanvas = canvasObj.AddComponent<Canvas>();
        overlayCanvas.renderMode = RenderMode.ScreenSpaceOverlay;
        overlayCanvas.sortingOrder = 100;

        CanvasScaler scaler = canvasObj.AddComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1920f, 1080f);

        canvasObj.AddComponent<GraphicRaycaster>();

        // Top HUD Banner (non-blocking)
        hudPanel = new GameObject("SessionHUD");
        hudPanel.transform.SetParent(canvasObj.transform, false);
        Image hudBg = hudPanel.AddComponent<Image>();
        hudBg.color = new Color(0f, 0f, 0f, 0.65f);
        hudBg.raycastTarget = false;

        RectTransform hudRect = hudPanel.GetComponent<RectTransform>();
        hudRect.anchorMin = new Vector2(0.5f, 1f);
        hudRect.anchorMax = new Vector2(0.5f, 1f);
        hudRect.pivot = new Vector2(0.5f, 1f);
        hudRect.anchoredPosition = new Vector2(0f, -12f);
        hudRect.sizeDelta = new Vector2(900f, 56f);

        GameObject hudTextObj = new GameObject("HUDText");
        hudTextObj.transform.SetParent(hudPanel.transform, false);
        hudText = hudTextObj.AddComponent<TextMeshProUGUI>();
        hudText.alignment = TextAlignmentOptions.Center;
        hudText.fontSize = 28f;
        hudText.color = Color.white;
        hudText.raycastTarget = false;

        RectTransform hudTextRect = hudText.GetComponent<RectTransform>();
        hudTextRect.anchorMin = Vector2.zero;
        hudTextRect.anchorMax = Vector2.one;
        hudTextRect.offsetMin = new Vector2(16f, 4f);
        hudTextRect.offsetMax = new Vector2(-16f, -4f);

        // Final Results Panel
        resultsPanel = new GameObject("FinalResultsPanel");
        resultsPanel.transform.SetParent(canvasObj.transform, false);
        Image backdrop = resultsPanel.AddComponent<Image>();
        backdrop.color = new Color(0f, 0f, 0f, 0.8f);

        RectTransform backdropRect = resultsPanel.GetComponent<RectTransform>();
        backdropRect.anchorMin = Vector2.zero;
        backdropRect.anchorMax = Vector2.one;
        backdropRect.offsetMin = Vector2.zero;
        backdropRect.offsetMax = Vector2.zero;

        GameObject cardObj = new GameObject("ResultsCard");
        cardObj.transform.SetParent(resultsPanel.transform, false);
        Image cardBg = cardObj.AddComponent<Image>();
        cardBg.color = new Color(0.14f, 0.16f, 0.22f, 0.98f);

        RectTransform cardRect = cardObj.GetComponent<RectTransform>();
        cardRect.anchorMin = new Vector2(0.5f, 0.5f);
        cardRect.anchorMax = new Vector2(0.5f, 0.5f);
        cardRect.pivot = new Vector2(0.5f, 0.5f);
        cardRect.sizeDelta = new Vector2(900f, 560f);

        // Title
        GameObject titleObj = new GameObject("Title");
        titleObj.transform.SetParent(cardObj.transform, false);
        TextMeshProUGUI titleText = titleObj.AddComponent<TextMeshProUGUI>();
        titleText.text = "FINAL SCORES";
        titleText.alignment = TextAlignmentOptions.Center;
        titleText.fontSize = 48f;
        titleText.fontStyle = FontStyles.Bold;
        titleText.color = Color.white;

        RectTransform titleRect = titleText.GetComponent<RectTransform>();
        titleRect.anchorMin = new Vector2(0.5f, 1f);
        titleRect.anchorMax = new Vector2(0.5f, 1f);
        titleRect.pivot = new Vector2(0.5f, 1f);
        titleRect.anchoredPosition = new Vector2(0f, -32f);
        titleRect.sizeDelta = new Vector2(820f, 70f);

        // Body
        GameObject bodyObj = new GameObject("ScoresBody");
        bodyObj.transform.SetParent(cardObj.transform, false);
        resultsBodyText = bodyObj.AddComponent<TextMeshProUGUI>();
        resultsBodyText.alignment = TextAlignmentOptions.Center;
        resultsBodyText.fontSize = 30f;
        resultsBodyText.color = new Color(0.92f, 0.94f, 0.98f, 1f);

        RectTransform bodyRect = resultsBodyText.GetComponent<RectTransform>();
        bodyRect.anchorMin = new Vector2(0.5f, 0.5f);
        bodyRect.anchorMax = new Vector2(0.5f, 0.5f);
        bodyRect.pivot = new Vector2(0.5f, 0.5f);
        bodyRect.anchoredPosition = new Vector2(0f, 30f);
        bodyRect.sizeDelta = new Vector2(820f, 260f);

        // Winner text
        GameObject winnerObj = new GameObject("WinnerText");
        winnerObj.transform.SetParent(cardObj.transform, false);
        resultsWinnerText = winnerObj.AddComponent<TextMeshProUGUI>();
        resultsWinnerText.alignment = TextAlignmentOptions.Center;
        resultsWinnerText.fontSize = 36f;
        resultsWinnerText.fontStyle = FontStyles.Bold;
        resultsWinnerText.color = new Color(1f, 0.85f, 0.3f, 1f);

        RectTransform winnerRect = resultsWinnerText.GetComponent<RectTransform>();
        winnerRect.anchorMin = new Vector2(0.5f, 0f);
        winnerRect.anchorMax = new Vector2(0.5f, 0f);
        winnerRect.pivot = new Vector2(0.5f, 0f);
        winnerRect.anchoredPosition = new Vector2(0f, 115f);
        winnerRect.sizeDelta = new Vector2(820f, 60f);

        // Play Again button
        GameObject btnObj = new GameObject("PlayAgainButton");
        btnObj.transform.SetParent(cardObj.transform, false);
        Image btnImage = btnObj.AddComponent<Image>();
        btnImage.color = new Color(0.2f, 0.65f, 0.35f, 1f);

        Button btn = btnObj.AddComponent<Button>();
        btn.onClick.AddListener(RestartLoop);

        RectTransform btnRect = btnObj.GetComponent<RectTransform>();
        btnRect.anchorMin = new Vector2(0.5f, 0f);
        btnRect.anchorMax = new Vector2(0.5f, 0f);
        btnRect.pivot = new Vector2(0.5f, 0f);
        btnRect.anchoredPosition = new Vector2(0f, 32f);
        btnRect.sizeDelta = new Vector2(280f, 64f);

        GameObject btnLabelObj = new GameObject("Label");
        btnLabelObj.transform.SetParent(btnObj.transform, false);
        TextMeshProUGUI btnLabel = btnLabelObj.AddComponent<TextMeshProUGUI>();
        btnLabel.text = "Play Again";
        btnLabel.alignment = TextAlignmentOptions.Center;
        btnLabel.fontSize = 28f;
        btnLabel.fontStyle = FontStyles.Bold;
        btnLabel.color = Color.white;

        RectTransform btnLabelRect = btnLabel.GetComponent<RectTransform>();
        btnLabelRect.anchorMin = Vector2.zero;
        btnLabelRect.anchorMax = Vector2.one;
        btnLabelRect.offsetMin = Vector2.zero;
        btnLabelRect.offsetMax = Vector2.zero;

        resultsPanel.SetActive(false);
    }

    private void RefreshOverlayUI()
    {
        if (!showBuiltInOverlay)
        {
            return;
        }

        EnsureOverlayUI();

        bool showHud = CurrentPhase == GamePhase.TomatoThrow || CurrentPhase == GamePhase.Plinko;
        hudPanel.SetActive(showHud);
        resultsPanel.SetActive(CurrentPhase == GamePhase.Results);

        if (showHud)
        {
            int pNum = CurrentPlayerNumber;
            int total = GetTotalScore(CurrentPlayerIndex);

            if (CurrentPhase == GamePhase.TomatoThrow)
            {
                hudText.text =
                    $"Player {pNum}  |  Tomato Throw  |  Time: {Mathf.CeilToInt(tomatoTimeRemaining)}s  |  Points: {total}";
            }
            else
            {
                hudText.text =
                    $"Player {pNum}  |  Plinko  |  Drops Left: {plinkoDropsRemaining}  |  Points: {total}";
            }
        }
        else if (CurrentPhase == GamePhase.Results)
        {
            StringBuilder sb = new StringBuilder();
            for (int i = 0; i < 4; i++)
            {
                sb.AppendLine(
                    $"Player {i + 1}   —   Tomato: {tomatoScores[i]}   |   Plinko: {plinkoScores[i]}   |   Total: {GetTotalScore(i)}"
                );
            }

            resultsBodyText.text = sb.ToString();

            List<int> winners = GetWinners();
            if (winners.Count == 1)
            {
                int w = winners[0];
                resultsWinnerText.text = $"Player {w + 1} Wins with {GetTotalScore(w)} points!";
            }
            else
            {
                StringBuilder tied = new StringBuilder("Tie: ");
                for (int i = 0; i < winners.Count; i++)
                {
                    if (i > 0) tied.Append(", ");
                    tied.Append($"Player {winners[i] + 1}");
                }

                tied.Append($" ({GetTotalScore(winners[0])} pts)");
                resultsWinnerText.text = tied.ToString();
            }
        }
    }
}
