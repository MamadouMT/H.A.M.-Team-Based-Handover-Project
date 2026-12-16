using UnityEngine;
using UnityEngine.InputSystem;

public class TomatoShooter : MonoBehaviour
{
    public GameObject tomatoPrefab;
    public Camera mainCamera;

    [Header("Round & Turn Settings")]
    [Tooltip("Leave unchecked during the 20s timed round so the active player can throw freely until time runs out.")]
    [SerializeField] private bool useLimitedThrowsPerTurn = false;
    [Min(1)]
    [SerializeField] private int throwsPerTurn = 1;
    [SerializeField] private bool waitForTomatoToFinish = false;

    private bool roundActive;
    private int roundStartFrame = -1;
    private int throwsRemaining;
    private int activeProjectiles;

    private void Start()
    {
        if (mainCamera == null)
        {
            mainCamera = Camera.main;
        }

        throwsRemaining = throwsPerTurn;

        // If there's no active StartButton in this scene, allow shooting immediately
        StartButton startButton = FindFirstObjectByType<StartButton>();
        roundActive = startButton == null || !startButton.gameObject.activeInHierarchy;

        if (GameSessionManager.HasInstance)
        {
            GameSessionManager.Instance.OnSessionUpdated += HandleSessionUpdated;
        }
    }

    private void OnDestroy()
    {
        if (GameSessionManager.HasInstance)
        {
            GameSessionManager.Instance.OnSessionUpdated -= HandleSessionUpdated;
        }
    }

    public void StartRound()
    {
        roundActive = true;
        roundStartFrame = Time.frameCount;
        throwsRemaining = throwsPerTurn;
    }

    public void StopRound()
    {
        roundActive = false;
    }

    private void Update()
    {
        if (!roundActive || Time.frameCount == roundStartFrame)
        {
            return;
        }

        if (useLimitedThrowsPerTurn)
        {
            if (waitForTomatoToFinish && activeProjectiles > 0)
            {
                return;
            }

            if (throwsRemaining <= 0)
            {
                return;
            }
        }

        if (Mouse.current != null && Mouse.current.leftButton.wasPressedThisFrame)
        {
            ShootTomato();
        }
    }

    private void ShootTomato()
    {
        if (tomatoPrefab == null || mainCamera == null)
        {
            return;
        }

        Vector2 mousePosition = Mouse.current.position.ReadValue();

        Vector3 targetPosition = mainCamera.ScreenToWorldPoint(
            new Vector3(mousePosition.x, mousePosition.y, -mainCamera.transform.position.z)
        );

        targetPosition.z = 0;

        GameObject tomato = Instantiate(
            tomatoPrefab,
            transform.position,
            Quaternion.identity
        );

        int shooterIndex = GameSessionManager.Instance.CurrentPlayerIndex;

        TomatoProjectile projectile = tomato.GetComponent<TomatoProjectile>();

        if (useLimitedThrowsPerTurn)
        {
            throwsRemaining--;
        }

        if (projectile != null)
        {
            activeProjectiles++;
            projectile.Launch(targetPosition, shooterIndex, HandleProjectileFinished);
        }

        if (useLimitedThrowsPerTurn && (!waitForTomatoToFinish || projectile == null) && throwsRemaining <= 0)
        {
            AdvanceTurn();
        }
    }

    private void HandleProjectileFinished()
    {
        activeProjectiles = Mathf.Max(0, activeProjectiles - 1);

        if (useLimitedThrowsPerTurn && waitForTomatoToFinish && throwsRemaining <= 0 && activeProjectiles == 0)
        {
            AdvanceTurn();
        }
    }

    private void AdvanceTurn()
    {
        throwsRemaining = throwsPerTurn;
    }

    private void HandleSessionUpdated()
    {
        if (GameSessionManager.Instance.CurrentPhase != GamePhase.TomatoThrow)
        {
            roundActive = false;
        }
    }
}