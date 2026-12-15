using UnityEngine;
using UnityEngine.UI;

public class FadeInOut : MonoBehaviour
{
    private Image _img;
    private bool _isPlay = false;
    private bool _goingDown = true;

    [SerializeField] private float _speed = 0.05f;

    void Start()
    {
        _img = GetComponent<Image>();
        StartSceneEventManage.Instance.e_GameStarted += DisableAction;
    }

    private void Update()
    {
        if (_isPlay) { return; }
        FadeTheScreen();
        if (_goingDown && _img.color.r <= 0.6f)
        {
            _goingDown = false;
        }
        if (!_goingDown && _img.color.r >= 1f)
        {
            _goingDown = true;
        }
    }

    void DisableAction()
    {
        _isPlay = false;
    }

    void FadeTheScreen()
    {
        UnityEngine.Color col_sr = _img.color;
        float speed_dt = _speed * Time.deltaTime;
        if (_goingDown)
        {
            _img.color = new Color(_img.color.r - speed_dt, _img.color.g - speed_dt, _img.color.b - speed_dt, _img.color.a);
        }
        else
        {
            _img.color = new Color(_img.color.r + speed_dt, _img.color.g + speed_dt, _img.color.b + speed_dt, _img.color.a);
        }
    }
}
