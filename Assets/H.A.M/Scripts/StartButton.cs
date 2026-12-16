using UnityEngine;

public class StartButton : MonoBehaviour
{ 
    public Animator animator;

    public GameObject[] objectsToHide;

    public void PlayAnimation()
    {
        Debug.Log("Raising the curtains!");

        if (animator != null)
        {
            animator.SetTrigger("CurtainUp");
        }

        foreach (GameObject obj in objectsToHide)
        {
            if (obj != null)
            {
                obj.SetActive(false);
            }
        }

        TimerToPlinko timer = FindFirstObjectByType<TimerToPlinko>();
        if (timer == null)
        {
            GameObject timerObj = new GameObject("Time Limit");
            timer = timerObj.AddComponent<TimerToPlinko>();
        }

        timer.StartRoundTimer();

        TomatoShooter shooter = FindFirstObjectByType<TomatoShooter>();
        if (shooter != null)
        {
            shooter.StartRound();
        }
    }
}
