using UnityEngine;
using UnityEngine.SceneManagement; // Needed for scene loading

public class TimedSceneController : MonoBehaviour
{
    [Tooltip("Time in seconds before action occurs.")]
    public float timeLimit = 10f;

    [Tooltip("If true, pauses the game. If false, ends the scene.")]
    public bool pauseInsteadOfEnd = true;

    private float timer;

    void Start()
    {
        // Initialize timer
        timer = 0f;
    }

    void Update()
    {
        // Increment timer using deltaTime
        timer += Time.deltaTime;

        // When time limit reached
        if (timer >= timeLimit)
        {
            if (pauseInsteadOfEnd)
            {
                PauseGame();
            }
            else
            {
                EndScene();
            }
        }
    }

    private void PauseGame()
    {
        Time.timeScale = 0f; // Stops physics and animations
        Debug.Log("Game paused after " + timeLimit + " seconds.");
        enabled = false; // Stop further Update calls
    }

    /// Ends the scene by loading another scene.
    private void EndScene()
    {
        Debug.Log("Ending scene after " + timeLimit + " seconds.");
        SceneManager.LoadScene("Plinko");
    }
}
