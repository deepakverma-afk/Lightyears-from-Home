
using UnityEngine;

[RequireComponent(typeof(CharacterController))]
[RequireComponent(typeof(AudioSource))]
public class ForestFootsteps : MonoBehaviour
{
    [Header("Footstep sound")]
    [SerializeField] private AudioClip[] leftFootsteps;
    [SerializeField] private AudioClip[] rightFootsteps;

    [Header("Settings")]
    [SerializeField] private float stepInterval = 0.45f;
    [SerializeField] private float minimumSpeed = 0.15f;

    private CharacterController controller;
    private AudioSource audioSource;

    private float stepTimer;
    private bool leftFoot = true;
    private bool wasMoving;

    void Awake()
    {
        controller = GetComponent<CharacterController>();
        audioSource = GetComponent<AudioSource>();
    }

    void Update()
    {
        bool isMoving =
            controller.isGrounded &&
            controller.velocity.magnitude > minimumSpeed;

        if (!isMoving)
        {
            stepTimer = 0f;
            wasMoving = false;
            
            audioSource.Stop();
            return;
        }
        
        if (!wasMoving)
        {
            PlayFootstep();
            stepTimer = stepInterval;
            wasMoving = true;
            return;
        }

        stepTimer -= Time.deltaTime;

        if (stepTimer <= 0f)
        {
            PlayFootstep();
            stepTimer = stepInterval;
        }
    }

    void PlayFootstep()
    {
        AudioClip[] clips = leftFoot ? leftFootsteps : rightFootsteps;

        if (clips == null || clips.Length == 0)
            return;

        AudioClip clip = clips[Random.Range(0, clips.Length)];

        // ts shall prevent the footsteps from overlapping
        audioSource.Stop();
        audioSource.clip = clip;
        audioSource.Play();

        leftFoot = !leftFoot;
    }
}
