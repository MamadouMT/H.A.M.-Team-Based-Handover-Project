using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class SceneLoader : MonoBehaviour
{
    public string Plinko;
    public Image transitionImage;
    public float fadeTime = 1f;

    void Start()
    {
        DontDestroyOnLoad(this.gameObject);
        SceneManager.sceneLoaded += OnSceneLoad;
    }

    void OnSceneLoad(Scene scene, LoadSceneMode mode)
    {
        // Fade in
        transitionImage.color = new Color(0, 0, 0, 1f);
        StartCoroutine(FadeOutTransition());
    }

    System.Collections.IEnumerator FadeOutTransition()
    {
        float t = 0f;
        while (t < fadeTime)
        {
            t += Time.deltaTime;
            transitionImage.color = new Color(0, 0, 0, Mathf.Lerp(1f, 0f, t / fadeTime));
            yield return null;
        }
        // Load next scene
        SceneManager.LoadScene(Plinko);
    }

    void OnDestroy()
    {
        SceneManager.sceneLoaded -= OnSceneLoad;
    }
}
