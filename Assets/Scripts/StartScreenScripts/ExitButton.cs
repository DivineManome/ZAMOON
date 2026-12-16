using UnityEngine;
using UnityEngine.UI;

public class ExitButton : MonoBehaviour
{
    Button _exitButton;

    void Start()
    {
        _exitButton = GetComponent<Button>();
        _exitButton.onClick.AddListener(EndGame);
    }

    void EndGame()
    {
#if UNITY_EDITOR
        // Stops Play Mode when testing inside the Unity Editor
        UnityEditor.EditorApplication.isPlaying = false;
#else
            // Closes the application in a standalone build (Windows, Mac, Android, etc.)
            Application.Quit();
#endif
    }
}
