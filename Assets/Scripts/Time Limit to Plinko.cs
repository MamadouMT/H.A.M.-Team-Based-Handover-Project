using UnityEngine;
using UnityEngine.SceneManagement;

public class TimerToPlinko : MonoBehaviour
{
    public float timeLimit = 20f;

    [Tooltip("Leave unchecked so the 20-second timer starts when the Start Game button is clicked.")]
    [SerializeField] private bool startImmediatelyIfStartButtonExists = false;

    private float remainingTime;
    private bool isRunning;

    private void Start()
    {
        if (isRunning)
        {
            return;
        }

        remainingTime = timeLimit;
        GameSessionManager.Instance.SetTomatoTimerDisplay(remainingTime);

        bool hasStartButton = FindFirstObjectByType<StartButton>() != null;
        if (!hasStartButton || startImmediatelyIfStartButtonExists)
        {
            StartRoundTimer();
        }
    }

    public void StartRoundTimer()
    {
        if (isRunning)
        {
            return;
        }

        remainingTime = timeLimit;
        isRunning = true;
        GameSessionManager.Instance.SetTomatoTimerDisplay(remainingTime);
    }

    private void Update()
    {
        if (!isRunning)
        {
            return;
        }

        remainingTime -= Time.deltaTime;
        GameSessionManager.Instance.SetTomatoTimerDisplay(remainingTime);

        if (remainingTime <= 0f)
        {
            remainingTime = 0f;
            isRunning = false;
            LoadPlinko();
        }
    }

    private void LoadPlinko()
    {
        TomatoShooter shooter = FindFirstObjectByType<TomatoShooter>();
        if (shooter != null)
        {
            shooter.StopRound();
        }

        if (GameSessionManager.HasInstance)
        {
            GameSessionManager.Instance.FinishTomatoThrowRound();
        }
        else
        {
            SceneManager.LoadScene("Plinko");
        }
    }
}
