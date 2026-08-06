using UnityEngine;
using UnityEngine.InputSystem;

public class FlipperController : MonoBehaviour
{
    [SerializeField] bool isLeftFlipper = true;
    [SerializeField] float restAngle = 0f;
    [SerializeField] float flipAngle = -40f;
    [SerializeField] float rotationSpeed = 720f;
    [SerializeField] float hitForce = 1.2f;

    Rigidbody rb;
    Quaternion initialLocalRotation;
    float currentAngle;
    bool wasHeld;
    bool isSwinging;

    void Awake()
    {
        initialLocalRotation = transform.localRotation;
        rb = GetComponent<Rigidbody>();
        rb.isKinematic = true;
        rb.useGravity = false;
        rb.interpolation = RigidbodyInterpolation.Interpolate;
    }

    void FixedUpdate()
    {
        bool held = Keyboard.current != null &&
            (isLeftFlipper ? Keyboard.current.leftShiftKey.isPressed : Keyboard.current.rightShiftKey.isPressed);
        held |= TouchInput.SideHeld(isLeftFlipper ? -1 : 1);
        if (held && !wasHeld && AudioManager.Instance != null) AudioManager.Instance.PlayFlipper();
        wasHeld = held;
        float target = held ? flipAngle : restAngle;
        currentAngle = Mathf.MoveTowards(currentAngle, target, rotationSpeed * Time.fixedDeltaTime);
        isSwinging = held && !Mathf.Approximately(currentAngle, flipAngle);
        Quaternion localRot = initialLocalRotation * Quaternion.Euler(0f, currentAngle, 0f);
        rb.MoveRotation(transform.parent.rotation * localRot);
    }

    void OnCollisionEnter(Collision collision) { Kick(collision); }
    void OnCollisionStay(Collision collision) { Kick(collision); }

    // Kinematic MoveRotation alone transfers almost no momentum to the ball,
    // so a mid-swing contact gets an explicit uphill impulse instead.
    void Kick(Collision collision)
    {
        if (!isSwinging || !collision.collider.CompareTag("Ball")) return;
        Vector3 uphill = -transform.parent.forward;
        collision.rigidbody.AddForce(uphill * hitForce, ForceMode.Impulse);
    }
}
