using System;
using System.Collections;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.SceneManagement;

public class StartSceneEventManage : MonoBehaviour
{
    public static StartSceneEventManage Instance;

    public event Action e_GameStarted;
    private string _nextScene = "Game";

    private void Awake()
    {
        Instance = this;
    }

    public void StartGame()
    {
        e_GameStarted?.Invoke();
        StartCoroutine(LoadNextScene());
    }

    private IEnumerator LoadNextScene()
    {
        yield return new WaitForSeconds(2);
        SceneManager.LoadScene(_nextScene);
    }
}
