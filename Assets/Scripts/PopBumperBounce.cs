using UnityEngine;

public class PopBumperBounce : MonoBehaviour
{
    [SerializeField] float bounceForce = 3f;
    [SerializeField] int scoreValue = 10;
    [SerializeField] float hitCooldown = 0.15f;

    float lastHitTime = -999f;

    void OnCollisionEnter(Collision collision)
    {
        if (!collision.collider.CompareTag("Ball")) return;
        if (Time.time - lastHitTime < hitCooldown) return;
        lastHitTime = Time.time;

        // Flatten to the table plane — raw dir has an upward Y component (ball
        // center sits above bumper center) that launches the ball over the walls.
        Vector3 dir = collision.transform.position - transform.position;
        dir.y = 0f;
        dir = dir.sqrMagnitude > 0.0001f ? dir.normalized : -transform.forward;
        collision.rigidbody.AddForce(dir * bounceForce, ForceMode.Impulse);
        if (ScoreManager.Instance != null) ScoreManager.Instance.AddScore(scoreValue);
        if (AudioManager.Instance != null) AudioManager.Instance.PlayBumper();
    }
}
