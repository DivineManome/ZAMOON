using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UI;

public class TabManager : MonoBehaviour
{
    [SerializeField] private GameObject _mainScreenGroup;
    [SerializeField] private GameObject _settings;

    void Start()
    {
        StartSceneEventManage.Instance.e_OpenSettings += ChangeSettingsState;
    }

    void ChangeSettingsState(bool isOpen)
    {
        Debug.Log("Is changing state");
        if (isOpen) { _settings.SetActive(true); _mainScreenGroup.SetActive(false); }
        else { _mainScreenGroup.SetActive(true); _settings.SetActive(false); }
    }
}
