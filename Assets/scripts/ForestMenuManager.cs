using UnityEngine;
using System.Collections;

public class ForestMenuManager : MonoBehaviour
{
    [Header("Intro Audio")]
    [SerializeField] private AudioSource introAudio;
    [Header("Menu")]
    [SerializeField] private CanvasGroup menuPanel;
    [SerializeField] private float fadeDuration = 2f;

    [Header("Player Controls")]
    [SerializeField] private MonoBehaviour[] playerControls;

    private bool explorationStarted;

    void Awake()
    {
        // tjhis  locks the player movt
        SetPlayerControls(false);

        // menu
        menuPanel.alpha = 1f;
        menuPanel.interactable = true;
        menuPanel.blocksRaycasts = true;

        // click options
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }

    public void StartExploration()
    {
        if (explorationStarted) return;

        explorationStarted = true;
        introAudio.Play();
        StartCoroutine(BeginExploration());
    }

    IEnumerator BeginExploration()
    {
        float elapsed = 0f;

        menuPanel.interactable = false;
        menuPanel.blocksRaycasts = false;

        while (elapsed < fadeDuration)
        {
            elapsed += Time.deltaTime;

            menuPanel.alpha = Mathf.Lerp(
                1f, 0f, elapsed / fadeDuration
            );

            yield return null;
        }

        menuPanel.alpha = 0f;
        menuPanel.gameObject.SetActive(false);

        SetPlayerControls(true);

        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    void SetPlayerControls(bool state)
    {
        foreach (MonoBehaviour control in playerControls)
        {
            if (control != null)
                control.enabled = state;
        }
    }

    public void QuitGame()
    {
        Application.Quit();

#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#endif
    }
}
