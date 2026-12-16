using UnityEngine;
using UnityEngine.UI;

public class StartButton : MonoBehaviour
{
    Button _startButton;

    public AudioSource audioSource;
    public AudioClip sfxClip;

    void Start()
    {
        _startButton = GetComponent<Button>();
        _startButton.onClick.AddListener(StartSceneEventManage.Instance.StartGame);
        _startButton.onClick.AddListener(ClickSound);
    }

    void ClickSound()
    {
        audioSource.PlayOneShot(sfxClip);
    }
}
