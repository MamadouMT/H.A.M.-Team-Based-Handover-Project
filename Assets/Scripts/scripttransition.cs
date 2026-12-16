using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using System.Collections;

public class ScriptTransition : MonoBehaviour
{
    public Image transitionImage;
    public float fadeTime = 1f;

    [SerializeField] private string nextScene = "Plinko";

    private void Start()
    {
        DontDestroyOnLoad(gameObject);

        // Fade in when a scene starts
        transitionImage.color = new Color(0, 0, 0, 1);
        StartCoroutine(FadeIn());
    }

    public void LoadPlinko()
    {
        StartCoroutine(FadeAndLoad());
    }

    IEnumerator FadeIn()
    {
        float t = 0;

        while (t < fadeTime)
        {
            t += Time.deltaTime;

            transitionImage.color = new Color(
                0, 0, 0,
                Mathf.Lerp(1f, 0f, t / fadeTime)
            );

            yield return null;
        }
    }

    IEnumerator FadeAndLoad()
    {
        float t = 0;

        while (t < fadeTime)
        {
            t += Time.deltaTime;

            transitionImage.color = new Color(
                0, 0, 0,
                Mathf.Lerp(0f, 1f, t / fadeTime)
            );

            yield return null;
        }

        SceneManager.LoadScene(nextScene);
    }
}
