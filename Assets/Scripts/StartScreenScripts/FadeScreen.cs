using System.Drawing;
using UnityEngine;

public class FadeScreen : MonoBehaviour
{
    private SpriteRenderer _sr;
    private bool _isPlay = false;

    private void EnableAction()
    {
        _isPlay = true;
    }

    void Awake()
    {
        _sr = GetComponent<SpriteRenderer>();
        StartSceneEventManager.Instance.e_GameStarted += EnableAction;
    }

    void Update()
    {
        if (_isPlay && _sr.color.a <= 1)
        {
            FadeTheScreen();
        }
    }

    private void FadeTheScreen()
    {
        UnityEngine.Color col_sr = _sr.color;

        col_sr.a = Mathf.MoveTowards(col_sr.a, 0f, Time.deltaTime * 2f);

        _sr.color = col_sr;
    }
}
