using UnityEngine;
using UnityEngine.InputSystem;
using TMPro;

public class SpaceMovement : MonoBehaviour
{
    [SerializeField] private float thrustPower = 10f;
    [SerializeField] private GameObject collisionWarning;
    [SerializeField] private TMP_Text velocityText;
    [SerializeField] private float brakeStrength = 5f;

    [SerializeField] private GameObject stabilizationWarning;
    [SerializeField] private float rotationalBrakeStrength = 2f;

    private float verticalInput;
    private Rigidbody rb;
    private Coroutine warningCoroutine;
    private PlayerControls controls;
    private Vector2 moveInput;
    private System.Collections.IEnumerator HideCollisionWarning()
    {
        yield return new WaitForSeconds(2f);

        collisionWarning.SetActive(false);
        warningCoroutine = null;
    }

    void Awake()
    {
        rb = GetComponent<Rigidbody>();
        controls = new PlayerControls();
    }

    void Start()
    {
        collisionWarning.SetActive(false);
    }

    void OnEnable()
    {
        controls.Enable();
    }

    void OnDisable()
    {
        controls.Disable();
    }

    void OnCollisionEnter(Collision collision)
    {
        CollisionProperties properties =
            collision.gameObject.GetComponent<CollisionProperties>();

        if (properties != null)
        {
            float impactSpeed = collision.relativeVelocity.magnitude;

            Debug.Log("Hit: " + properties.objectName);
            Debug.Log("Impact Speed: " + impactSpeed);

            if (impactSpeed >= properties.impactThreshold)
            {
                Debug.Log("IMPACT!");
                collisionWarning.SetActive(true);
                if (warningCoroutine != null)
                {
                    StopCoroutine(warningCoroutine);
                }
                warningCoroutine = StartCoroutine(HideCollisionWarning());
            }
        }
    }

    void FixedUpdate()
    {
        if (Keyboard.current.vKey.isPressed)
        {
            rb.AddTorque(
                -rb.angularVelocity * rotationalBrakeStrength,
                ForceMode.Acceleration
            );

            rb.AddForce(
                -rb.linearVelocity * brakeStrength,
                ForceMode.Acceleration
            );
        }

        bool isMoving =
            rb.linearVelocity.magnitude > 0.1f ||
            rb.angularVelocity.magnitude > 0.05f;

        stabilizationWarning.SetActive(
            Keyboard.current.vKey.isPressed && isMoving
        );

        Vector3 movement = new Vector3(
            moveInput.x,
            verticalInput,
            moveInput.y
        ).normalized;

        Vector3 worldMovement = transform.TransformDirection(movement);

        rb.AddForce(worldMovement * thrustPower);
    }

    void Update()
    {
        if (controls.Player.Quit.WasPressedThisFrame())
        {
            Application.Quit();
            #if UNITY_EDITOR
            UnityEditor.EditorApplication.isPlaying = false;
            #endif
        }
        moveInput = controls.Player.Move.ReadValue<Vector2>();
        verticalInput = controls.Player.Vertical.ReadValue<float>();

        float speed = rb.linearVelocity.magnitude;
        velocityText.text = speed.ToString("F1") + " m/s";
    }
}
