using UnityEngine;
using System.Collections;

public class ControlsReminder : MonoBehaviour
{
    [SerializeField] private CanvasGroup canvasGroup;
    [SerializeField] private float display = 15f;
    [SerializeField] private float fade = 1.5f;

    void Start()
    {
        canvasGroup.alpha = 1f;
        StartCoroutine(HideReminder());
    }

    IEnumerator HideReminder()
    {
        yield return new WaitForSecondsRealtime(display);

        float elapsed = 0f;

        while (elapsed < fade)
        {
            elapsed += Time.unscaledDeltaTime;
            canvasGroup.alpha = 1f - (elapsed / fade);
            yield return null;
        }

        canvasGroup.alpha = 0f;
        gameObject.SetActive(false);
    }
}
