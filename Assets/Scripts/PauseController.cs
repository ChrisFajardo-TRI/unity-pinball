using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

public class PauseController : MonoBehaviour
{
    [SerializeField] GameObject pausedOverlay;

    bool paused;

    void Start()
    {
        if (pausedOverlay != null) pausedOverlay.SetActive(false);
    }

    void Update()
    {
        if (Keyboard.current == null) return;
        if (Keyboard.current.escapeKey.wasPressedThisFrame)
        {
            paused = !paused;
            Time.timeScale = paused ? 0f : 1f;
            if (pausedOverlay != null) pausedOverlay.SetActive(paused);
        }
        else if (paused && Keyboard.current.qKey.wasPressedThisFrame)
        {
            Time.timeScale = 1f;
            SceneManager.LoadScene("MainMenu");
        }
    }

    void OnDestroy()
    {
        Time.timeScale = 1f;
    }
}
