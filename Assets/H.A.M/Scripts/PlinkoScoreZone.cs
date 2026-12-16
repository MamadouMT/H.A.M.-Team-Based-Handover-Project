using UnityEngine;

public class PlinkoScoreZone : MonoBehaviour
{
    public int points = 10;

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Ball"))
        {
            PlinkoBallController ball =
                other.GetComponent<PlinkoBallController>();

            if (ball != null && ball.IsRespawning)
            {
                return;
            }

            GameSessionManager.Instance.AddScoreForCurrentPlayer(points);

            if (ball != null)
            {
                ball.Respawn();
            }
        }
    }
}