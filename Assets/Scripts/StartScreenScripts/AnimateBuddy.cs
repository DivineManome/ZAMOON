using UnityEngine;

public class AnimateBuddy : MonoBehaviour
{
    [SerializeField] private float _waitTime = 20.0f;
    private float _playTime = 4.0f;
    private float _timer;
    private Animator _animator;

    void Awake()
    {
        _animator = GetComponent<Animator>();
        _timer = 5.0f;
    }

    void Update()
    {
        if (_timer > 0f) { _timer -= Time.deltaTime; _animator.SetBool("IsPlaying", false); return; }
        if (_playTime <= 0f)
        {
            _timer = _waitTime;
            _playTime = 5.0f;
            _animator.SetBool("IsPlaying", false);
            return;
        }
        else
        {
            _playTime -= Time.deltaTime;
            _animator.SetBool("IsPlaying", true);
        }
    }
}
