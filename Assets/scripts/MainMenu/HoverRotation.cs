using UnityEngine;

public class HoverRotation : MonoBehaviour
{
    [SerializeField] private float rotationSpeed = 45f;

    void Update()
    {
        transform.Rotate(0f, 0f, rotationSpeed * Time.deltaTime);
    }
}