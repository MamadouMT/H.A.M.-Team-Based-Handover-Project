using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class PlayerSelectMenu : MonoBehaviour
{
    [Header("Selection Mode")]
    [Tooltip("Leave unchecked to allow toggling multiple players (1-4) at once. When checked, clicking one player picks who starts first for all 4 players.")]
    [SerializeField] private bool chooseStartingPlayerMode = false;

    [Header("Visual Indicators")]
    [Tooltip("Drag the GameObjects that show a player is active (e.g., Checkmarks, Borders) here. Index 0 is P1.")]
    public GameObject[] activeIndicators = new GameObject[4];

    private void Start()
    {
        if (chooseStartingPlayerMode && PlayerSelectManager.Instance != null)
        {
            for (int i = 0; i < 4; i++)
            {
                PlayerSelectManager.Instance.SetPlayerActive(i, true);
            }
        }

        // When the menu loads, make sure the visuals match the data
        RefreshAllIndicators();
    }

    // Method for UI Buttons to call when a player button is pressed
    public void TogglePlayer(int playerIndex)
    {
        if (PlayerSelectManager.Instance == null)
        {
            return;
        }

        if (chooseStartingPlayerMode)
        {
            PlayerSelectManager.Instance.SetStartingPlayer(playerIndex);
            RefreshAllIndicators();
            return;
        }

        // Toggle the player's active state in the PlayerSelectManager
        bool currentState = PlayerSelectManager.Instance.IsPlayerActive(playerIndex);
        PlayerSelectManager.Instance.SetPlayerActive(playerIndex, !currentState);

        // Update the visual GameObject to match the new state
        if (playerIndex >= 0 && playerIndex < activeIndicators.Length && activeIndicators[playerIndex] != null)
        {
            activeIndicators[playerIndex].SetActive(!currentState);
        }
    }

    // Ready button: start the Tomato Throw -> Plinko loop for all selected players
    public void StartNextScene()
    {
        if (PlayerSelectManager.Instance != null)
        {
            List<int> turnOrder;
            if (chooseStartingPlayerMode)
            {
                turnOrder = PlayerSelectManager.Instance.GetFourPlayerTurnOrder();
            }
            else
            {
                turnOrder = PlayerSelectManager.Instance.GetActivePlayerIndexes();
                if (turnOrder.Count == 0)
                {
                    PlayerSelectManager.Instance.SetPlayerActive(0, true);
                    turnOrder.Add(0);
                }
            }

            GameSessionManager.Instance.StartNewSession(turnOrder);
        }
        else
        {
            GameSessionManager.Instance.StartNewSession(0);
        }

        SceneManager.LoadScene("New.Tomato Throw");
    }

    private void RefreshAllIndicators()
    {
        if (PlayerSelectManager.Instance == null)
        {
            return;
        }

        for (int i = 0; i < activeIndicators.Length; i++)
        {
            if (activeIndicators[i] != null)
            {
                bool shouldShow = chooseStartingPlayerMode
                    ? i == PlayerSelectManager.Instance.StartingPlayerIndex
                    : PlayerSelectManager.Instance.IsPlayerActive(i);

                activeIndicators[i].SetActive(shouldShow);
            }
        }
    }
}
