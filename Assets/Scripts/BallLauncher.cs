using UnityEngine;
using UnityEngine.InputSystem;

public class BallLauncher : MonoBehaviour
{
    [SerializeField] Rigidbody ball;
    [SerializeField] float launchForce = 8f;

    Vector3 startPosition;
    Quaternion startRotation;

    void Awake()
    {
        startPosition = ball.position;
        startRotation = ball.rotation;
    }

    void Update()
    {
        if (GameManager.Instance != null && !GameManager.Instance.IsPlaying) return;
        // Touch launches only while the ball waits at the start position, so
        // flipper touches mid-game never re-fire the plunger.
        bool ballAtRest = (ball.position - startPosition).sqrMagnitude < 0.0025f;
        if ((Keyboard.current != null && Keyboard.current.spaceKey.wasPressedThisFrame) ||
            (ballAtRest && TouchInput.AnyTouchBegan()))
        {
            ResetBall();
            ball.AddForce(transform.forward * launchForce, ForceMode.Impulse);
            if (AudioManager.Instance != null) AudioManager.Instance.PlayLaunch();
        }
    }

    public void ResetBall()
    {
        ball.linearVelocity = Vector3.zero;
        ball.angularVelocity = Vector3.zero;
        ball.position = startPosition;
        ball.rotation = startRotation;
    }
}
