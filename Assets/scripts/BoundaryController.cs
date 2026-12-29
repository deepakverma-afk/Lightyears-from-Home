using UnityEngine;
using System.Collections;

public class BoundaryController : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private Transform boundaryCenter;
    [SerializeField] private Rigidbody playerRb;

    [Header("Warning Settings")]
    [SerializeField] private float warningDistance = 8000f;
    [SerializeField] private GameObject boundaryWarning;
    [SerializeField] private float flashInterval = 0.5f;
    [SerializeField] private AudioSource warningAudio;

    [Header("Boundary Settings")]
    [SerializeField] private float boundaryRadius = 10000f;
    [SerializeField] private float pushbackStrength = 2f;

    private Coroutine warningFlashCoroutine;
    private Coroutine beepCoroutine;

    private void Start()
    {
        warningAudio.Stop();
        boundaryWarning.SetActive(false);
    }

    private void FixedUpdate()
    {
        Vector3 offset = playerRb.position - boundaryCenter.position;
        float distance = offset.magnitude;

        bool approachingBoundary = distance >= warningDistance;
        // warning flash here
        if (approachingBoundary)
        {
            if (warningFlashCoroutine == null)
                warningFlashCoroutine = StartCoroutine(FlashWarning());

            if (beepCoroutine == null)
                beepCoroutine = StartCoroutine(PlayWarningBeep());
        }
        else
        {
            if (warningFlashCoroutine != null)
            {
                StopCoroutine(warningFlashCoroutine);
                warningFlashCoroutine = null;
            }

            if (beepCoroutine != null)
            {
                StopCoroutine(beepCoroutine);
                beepCoroutine = null;
            }

            boundaryWarning.SetActive(false);
            warningAudio.Stop();
        }

        if (distance > boundaryRadius)
        {
            Vector3 inwardDirection = -offset.normalized;
            float excessDistance = distance - boundaryRadius;

            playerRb.AddForce(
                inwardDirection * excessDistance * pushbackStrength,
                ForceMode.Acceleration
            );
        }
    }

    private IEnumerator FlashWarning()
    {
        while (true)
        {
            boundaryWarning.SetActive(!boundaryWarning.activeSelf);
            yield return new WaitForSeconds(flashInterval);
        }
    }

    private IEnumerator PlayWarningBeep()
    {
        while (true)
        {
            warningAudio.Play();
            yield return new WaitForSeconds(1f);
        }
    }

    private void OnDisable()
    {
        if (warningFlashCoroutine != null)
            StopCoroutine(warningFlashCoroutine);

        if (beepCoroutine != null)
            StopCoroutine(beepCoroutine);

        warningAudio.Stop();
    }
}
