using System;
using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlinkoBallController : MonoBehaviour
{
    public float minX = -4f;
    public float maxX = 4f;
    public float respawnDelay = 1.5f;

    public GameObject portalExit;
    public GameObject portal2Exit;

    [Header("Round Settings")]
    [Tooltip("0 uses GameSessionManager's PlinkoDropsPerRound (default 1). Set > 0 to override in this scene.")]
    [SerializeField] private int dropsPerRoundOverride = 0;
    [Tooltip("If the ball falls below this Y without hitting a score zone, it respawns and finishes the drop.")]
    [SerializeField] private float fallOutY = -6f;

    private Rigidbody2D rb;
    private Camera cam;
    private bool dropped = false;
    private bool isRespawning = false;
    private int dropsRemaining = 1;

    private Vector3 startingPosition;

    public bool IsRespawning => isRespawning;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        cam = Camera.main;

        startingPosition = transform.position;

        rb.bodyType = RigidbodyType2D.Kinematic;

        dropsRemaining = dropsPerRoundOverride > 0
            ? dropsPerRoundOverride
            : GameSessionManager.Instance.PlinkoDropsPerRound;

        GameSessionManager.Instance.SetPlinkoDropsRemaining(dropsRemaining);
    }

    void Update()
    {
        if (GameSessionManager.Instance.CurrentPhase == GamePhase.Results || dropsRemaining <= 0)
        {
            return;
        }

        if (dropped && !isRespawning && transform.position.y < fallOutY)
        {
            Respawn();
            return;
        }

        if (dropped || isRespawning || Mouse.current == null) return;

        Vector2 mousePosition = Mouse.current.position.ReadValue();
        Vector3 worldPosition = cam.ScreenToWorldPoint(mousePosition);

        float newX = Mathf.Clamp(worldPosition.x, minX, maxX);

        transform.position = new Vector3(
            newX,
            transform.position.y,
            transform.position.z
        );

        if (Mouse.current.leftButton.wasPressedThisFrame)
        {
            dropped = true;
            rb.bodyType = RigidbodyType2D.Dynamic;
        }
    }

    public void Respawn()
    {
        if (isRespawning) return;

        isRespawning = true;
        StartCoroutine(RespawnAfterDelay());
    }

    IEnumerator RespawnAfterDelay()
    {
        yield return new WaitForSeconds(respawnDelay);

        rb.bodyType = RigidbodyType2D.Kinematic;

        rb.linearVelocity = Vector2.zero;
        rb.angularVelocity = 0f;

        transform.position = startingPosition;
        transform.rotation = Quaternion.identity;

        dropped = false;
        isRespawning = false;

        dropsRemaining = Mathf.Max(0, dropsRemaining - 1);
        GameSessionManager.Instance.SetPlinkoDropsRemaining(dropsRemaining);

        if (dropsRemaining <= 0)
        {
            GameSessionManager.Instance.FinishPlinkoRound();
        }
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.gameObject.CompareTag("Portal"))
        {
            transform.position = portalExit.transform.position;

        }
    }
}