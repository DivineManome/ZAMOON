using UnityEngine;
using UnityEngine.UI;

public class StartButton : MonoBehaviour
{
    Button _startButton;

    void Awake()
    {
        _startButton = GetComponent<Button>();
        _startButton.onClick.AddListener(StartSceneEventManager.Instance.StartGame);
    }
}
