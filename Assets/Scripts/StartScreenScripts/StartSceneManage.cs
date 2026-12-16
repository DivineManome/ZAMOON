using System;
using System.Collections;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.SceneManagement;

public class StartSceneEventManage : MonoBehaviour
{
    public static StartSceneEventManage Instance;

    public event Action e_GameStarted;
    public event Action<bool> e_OpenSettings;
    private string _nextScene = "BeginArea";

    private bool _isOpen = false;

    private void Awake()
    {
        Instance = this;
    }

    public void StartGame()
    {
        e_GameStarted?.Invoke();
        StartCoroutine(LoadNextScene());
    }

    public void OpenCloseSettings()
    {
        _isOpen = !_isOpen;
        e_OpenSettings?.Invoke(_isOpen);
    }

    private IEnumerator LoadNextScene()
    {
        yield return new WaitForSeconds(2);
        SceneManager.LoadScene(_nextScene);
    }
}
