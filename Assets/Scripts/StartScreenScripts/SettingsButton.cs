using UnityEngine;
using UnityEngine.Audio;
using UnityEngine.UI;

public class SettingsButton : MonoBehaviour
{
    Button _settingsButton;

    public AudioSource audioSource;
    public AudioClip sfxClip;

    void Start()
    {
        _settingsButton = GetComponent<Button>();
        _settingsButton.onClick.AddListener(StartSceneEventManage.Instance.OpenCloseSettings);
        _settingsButton.onClick.AddListener(ClickSound);
    }

    void ClickSound()
    {
        audioSource.PlayOneShot(sfxClip);
    }
}
