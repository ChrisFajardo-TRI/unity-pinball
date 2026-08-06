using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class MainMenuController : MonoBehaviour
{
    [SerializeField] Text highScoreText;

    void Start()
    {
        if (highScoreText != null)
            highScoreText.text = $"High Score: {PlayerPrefs.GetInt("HighScore", 0)}";
    }

    void Update()
    {
        bool start = TouchInput.AnyTouchBegan();
        if (Keyboard.current != null)
        {
            start |= Keyboard.current.enterKey.wasPressedThisFrame || Keyboard.current.numpadEnterKey.wasPressedThisFrame;
            if (Keyboard.current.escapeKey.wasPressedThisFrame) Application.Quit();
        }
        if (start) SceneManager.LoadScene("SampleScene");
    }
}
