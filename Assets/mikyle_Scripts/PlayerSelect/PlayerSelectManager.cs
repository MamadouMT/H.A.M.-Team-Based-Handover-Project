using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class PlayerSelectManager : MonoBehaviour
{
    public static PlayerSelectManager Instance { get; private set; }

    [Header("Player States (P1, P2, P3, P4)")]
    [Tooltip("True means the player participates in the minigames.")]
    [SerializeField] private bool[] activePlayers = new bool[4];

    public IReadOnlyList<bool> ActivePlayers => activePlayers;
    public int StartingPlayerIndex { get; private set; } = 0;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);

        if (activePlayers.Length == 0)
        {
            activePlayers = new bool[4];
        }

        EnsureAtLeastOnePlayerIsActive();
    }

    public bool IsPlayerActive(int playerIndex)
    {
        return IsValidPlayerIndex(playerIndex) && activePlayers[playerIndex];
    }

    public void SetPlayerActive(int playerIndex, bool isActive)
    {
        if (IsValidPlayerIndex(playerIndex))
        {
            activePlayers[playerIndex] = isActive;
        }
    }

    public void SetStartingPlayer(int playerIndex)
    {
        if (IsValidPlayerIndex(playerIndex))
        {
            StartingPlayerIndex = playerIndex;
        }
    }

    public List<int> GetFourPlayerTurnOrder()
    {
        List<int> order = new List<int>(4);
        for (int offset = 0; offset < 4; offset++)
        {
            order.Add((StartingPlayerIndex + offset) % 4);
        }

        return order;
    }

    public void LoadMinigame(string sceneName)
    {
        SceneManager.LoadScene(sceneName);
    }

    public List<int> GetActivePlayerIndexes()
    {
        List<int> activePlayerIndexes = new List<int>();

        for (int playerIndex = 0; playerIndex < activePlayers.Length; playerIndex++)
        {
            if (activePlayers[playerIndex])
            {
                activePlayerIndexes.Add(playerIndex);
            }
        }

        return activePlayerIndexes;
    }

    private void EnsureAtLeastOnePlayerIsActive()
    {
        for (int playerIndex = 0; playerIndex < activePlayers.Length; playerIndex++)
        {
            if (activePlayers[playerIndex])
            {
                return;
            }
        }

        activePlayers[0] = true;
    }

    private bool IsValidPlayerIndex(int playerIndex)
    {
        return playerIndex >= 0 && playerIndex < activePlayers.Length;
    }
}
