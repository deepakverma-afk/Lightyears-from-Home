// fade screen n stuff
using UnityEngine;
using UnityEngine.SceneManagement;
using System.Collections;

public class LoadingScreen : MonoBehaviour
{
    [SerializeField] private string gameSceneName = "Physics_test";
    [SerializeField] private CanvasGroup fadeGroup;
    [SerializeField] private float fadeDuration = 1.5f;

    void Start()
    {
        DontDestroyOnLoad(gameObject);
        DontDestroyOnLoad(fadeGroup.transform.root.gameObject);

        // fade start completely black 
        fadeGroup.alpha = 1f;

        StartCoroutine(LoadGame());
    }

    IEnumerator LoadGame()
    {
        yield return new WaitForSecondsRealtime(0.5f);

        AsyncOperation operation =
            SceneManager.LoadSceneAsync(gameSceneName);

        operation.allowSceneActivation = false;

        while (operation.progress < 0.9f)
            yield return null;

        operation.allowSceneActivation = true;

        while (!operation.isDone)
            yield return null;

        // game start :0
        yield return StartCoroutine(FadeOut());

        Destroy(fadeGroup.transform.root.gameObject);
    }

    IEnumerator FadeOut()
    {
        float elapsed = 0f;

        while (elapsed < fadeDuration)
        {
            elapsed += Time.unscaledDeltaTime;
            fadeGroup.alpha = 1f - (elapsed / fadeDuration);
            yield return null;
        }

        fadeGroup.alpha = 0f;
    }
}
