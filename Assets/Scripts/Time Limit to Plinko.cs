using UnityEngine;
using UnityEngine.SceneManagement;

public class TimerToPlinko : MonoBehaviour
{
    [Header("Timer Settings")]
    public float timeLimit = 20f;

    [Tooltip("Automatically start the timer if a StartButton exists.")]
    [SerializeField]
    private bool startImmediatelyIfStartButtonExists = false;

    private float remainingTime;
    private bool isRunning = false;

    private void Start()
    {
        remainingTime = timeLimit;

        UpdateTimerDisplay();

        bool hasStartButton =
            FindFirstObjectByType<StartButton>() != null;

        if (!hasStartButton ||
            startImmediatelyIfStartButtonExists)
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

        UpdateTimerDisplay();
    }

    private void Update()
    {
        if (!isRunning)
        {
            return;
        }

        remainingTime -= Time.deltaTime;

        remainingTime = Mathf.Max(remainingTime, 0f);

        UpdateTimerDisplay();

        if (remainingTime <= 0f)
        {
            isRunning = false;

            LoadPlinko();
        }
    }

    private void UpdateTimerDisplay()
    {
        if (GameSessionManager.HasInstance)
        {
            GameSessionManager.Instance
                .SetTomatoTimerDisplay(remainingTime);
        }
    }

    private void LoadPlinko()
    {
        TomatoShooter shooter =
            FindFirstObjectByType<TomatoShooter>();

        if (shooter != null)
        {
            shooter.StopRound();
        }

        if (GameSessionManager.HasInstance)
        {
            GameSessionManager.Instance
                .FinishTomatoThrowRound();
        }
        else
        {
            SceneManager.LoadScene("Plinko");
        }
    }
}