using UnityEngine;
using UnityEngine.UI;

public class StartButton : MonoBehaviour
{
    Button _startButton;

    public AudioSource audioSource;
    public AudioClip sfxClip;
    public AudioClip sfxClipRiser;

    void Start()
    {
        _startButton = GetComponent<Button>();
        _startButton.onClick.AddListener(StartSceneEventManage.Instance.StartGame);
        _startButton.onClick.AddListener(ClickSound);
    }

    void ClickSound()
    {
        audioSource.PlayOneShot(sfxClip);
        audioSource.PlayOneShot(sfxClipRiser);
    }
}
