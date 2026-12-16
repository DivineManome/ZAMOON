using UnityEngine;
using UnityEngine.UI;

public class SettingsButton : MonoBehaviour
{
    Button _settingsButton;

    void Start()
    {
        _settingsButton = GetComponent<Button>();
        _settingsButton.onClick.AddListener(StartSceneEventManage.Instance.OpenCloseSettings);
    }
}
