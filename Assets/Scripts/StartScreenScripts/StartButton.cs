using UnityEngine;
using UnityEngine.UI;

public class StartButton : MonoBehaviour
{
    Button _startButton;

    void Start()
    {
        _startButton = GetComponent<Button>();
        _startButton.onClick.AddListener(StartSceneEventManage.Instance.StartGame);
    }
}
