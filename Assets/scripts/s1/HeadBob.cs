using UnityEngine;
using UnityEngine.InputSystem;

public class CameraHeadBob : MonoBehaviour
{
    [Header("Position Movement")]
    [SerializeField] private float movementAmount = 0.015f;
    [SerializeField] private float movementSpeed = 0.7f;

    [Header("Smoothing")]
    [SerializeField] private float smoothSpeed = 3f;

    private Vector3 startPosition;
    private Vector3 currentOffset;

    private float noiseOffset;

    void Start()
    {
        startPosition = transform.localPosition;
        noiseOffset = Random.Range(0f, 1000f);
    }

    void Update()
    {
        bool isMoving = false;

        if (Keyboard.current != null)
        {
            isMoving =
                Keyboard.current.wKey.isPressed ||
                Keyboard.current.aKey.isPressed ||
                Keyboard.current.sKey.isPressed ||
                Keyboard.current.dKey.isPressed;
        }

        Vector3 targetOffset = Vector3.zero;

        if (isMoving)
        {
            float time = Time.time * movementSpeed;

            float x = Mathf.PerlinNoise(noiseOffset, time) - 0.5f;
            float y = Mathf.PerlinNoise(noiseOffset + 100f, time) - 0.5f;
            float z = Mathf.PerlinNoise(noiseOffset + 200f, time) - 0.5f;

            targetOffset = new Vector3(x, y, z) * movementAmount;
        }

        currentOffset = Vector3.Lerp(
            currentOffset,
            targetOffset,
            smoothSpeed * Time.deltaTime
        );

        transform.localPosition = startPosition + currentOffset;
    }
}