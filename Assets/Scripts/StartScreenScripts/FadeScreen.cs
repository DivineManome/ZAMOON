using UnityEngine;
using UnityEngine.UI;

public class FadeScreen : MonoBehaviour
{
    private Image _img;
    private bool _isPlay = false;
    [SerializeField] private float _speed = 2f;
    [SerializeField] private float _delayTimer = 1.0f;

    private void EnableAction()
    {
        _isPlay = true;
    }

    void Start()
    {
        _img = GetComponent<Image>();
        StartSceneEventManage.Instance.e_GameStarted += EnableAction;
    }

    void Update()
    {
        if (!_isPlay || _img.color.a >= 1) { return; }
        if (_delayTimer <= 0)
        {
            FadeTheScreen();
        }
        else
        {
            _delayTimer -= Time.deltaTime;
        }

    }

    private void FadeTheScreen()
    {
        UnityEngine.Color col_sr = _img.color;

        col_sr.a = Mathf.MoveTowards(col_sr.a, 1f, Time.deltaTime * _speed);

        _img.color = col_sr;
    }
}
