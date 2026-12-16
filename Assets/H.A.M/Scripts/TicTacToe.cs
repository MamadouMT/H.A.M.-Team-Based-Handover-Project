using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class TicTacToe : MonoBehaviour
{
    public Button[] cells;
    public TMP_Text statusText;

    private string currentPlayer = "X";
    private string[] board = new string[9];
    private bool gameOver = false;

    void Start()
    {
        for (int i = 0; i < cells.Length; i++)
        {
            int index = i;
            cells[i].onClick.AddListener(() => CellClicked(index));
        }

        statusText.text = "Player X Turn";
    }

    void CellClicked(int index)
    {
        if (gameOver || board[index] != "")
            return;

        board[index] = currentPlayer;

        cells[index].GetComponentInChildren<TMP_Text>().text = currentPlayer;

        if (CheckWinner())
        {
            statusText.text = "Player " + currentPlayer + " Wins!";
            gameOver = true;
            return;
        }

        if (CheckDraw())
        {
            statusText.text = "Draw!";
            gameOver = true;
            return;
        }

        currentPlayer = currentPlayer == "X" ? "O" : "X";

        statusText.text = "Player " + currentPlayer + " Turn";
    }

    bool CheckWinner()
    {
        int[,] winPatterns =
        {
            {0,1,2},
            {3,4,5},
            {6,7,8},

            {0,3,6},
            {1,4,7},
            {2,5,8},

            {0,4,8},
            {2,4,6}
        };

        for (int i = 0; i < 8; i++)
        {
            int a = winPatterns[i, 0];
            int b = winPatterns[i, 1];
            int c = winPatterns[i, 2];

            if (board[a] != "" &&
                board[a] == board[b] &&
                board[a] == board[c])
            {
                return true;
            }
        }

        return false;
    }

    bool CheckDraw()
    {
        for (int i = 0; i < board.Length; i++)
        {
            if (board[i] == "")
                return false;
        }

        return true;
    }

    public void ResetGame()
    {
        gameOver = false;
        currentPlayer = "X";

        for (int i = 0; i < board.Length; i++)
        {
            board[i] = "";
            cells[i].GetComponentInChildren<TMP_Text>().text = "";
        }

        statusText.text = "Player X Turn";
    }
}