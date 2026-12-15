using System;
using UnityEngine;

public class StartSceneEventManager
{
    public static StartSceneEventManager Instance;

    public event Action e_GameStarted;

    private void Awake()
    {
        Instance = this;
    }

    public void StartGame()
    {
        e_GameStarted?.Invoke();
    }
}
