using UnityEngine;

public class BallDrain : MonoBehaviour
{
    void OnTriggerEnter(Collider other)
    {
        if (!other.CompareTag("Ball")) return;
        GameManager.Instance.BallDrained();
    }
}
