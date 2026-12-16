using UnityEngine;

public class DoubleDoors : MonoBehaviour
{
    [Header("Components")]
    [SerializeField] private Transform _leftDoorPivot;
    [SerializeField] private Transform _rightDoorPivot;
    [SerializeField] private SpriteRenderer _leftDoorRenderer;
    [SerializeField] private SpriteRenderer _rightDoorRenderer;

    [Header("")]
    [SerializeField] private EnemyController _enemyKilledToUnlock; // only used for the two locked doors

    [Header("Sprites")]
    [SerializeField] private Sprite _lockedSprite;
    [SerializeField] private Sprite _unlockedSprite;

    [Header("Variables")]
    [SerializeField] private bool _locked = false;
    [SerializeField] private float _maxSlideDistance = 2f;
    [SerializeField] private float _slideSpeed = 1f;

    private float _currentSlideDistance;
    private bool _playerIsNearby = false;

    private void Awake()
    {
        UpdateSprites();
        if (_enemyKilledToUnlock != null) { _enemyKilledToUnlock.EnemyDied += Unlock; }
    }

    private void OnDestroy()
    {
        if (_enemyKilledToUnlock != null) { _enemyKilledToUnlock.EnemyDied -= Unlock; }
    }

    private void Update()
    {
        if (_locked) { return; }

        if (_playerIsNearby && _currentSlideDistance < _maxSlideDistance) // open doors
        {
            _currentSlideDistance = Mathf.MoveTowards(_currentSlideDistance, _maxSlideDistance, _slideSpeed * Time.deltaTime);
            SlideDoors();
        }
        else if (!_playerIsNearby && _currentSlideDistance > 0f) // close doors
        {
            _currentSlideDistance = Mathf.MoveTowards(_currentSlideDistance, 0f, _slideSpeed * Time.deltaTime);
            SlideDoors();
        }
    }

    private void SlideDoors()
    {
        _leftDoorPivot.localPosition = Vector3.left * _currentSlideDistance;
        _rightDoorPivot.localPosition = Vector3.right * _currentSlideDistance;
    }

    public void Lock()
    {
        _locked = true;
        UpdateSprites();
    }

    public void Unlock()
    {
        _locked = false;
        UpdateSprites();
    }

    private void UpdateSprites()
    {
        Sprite sprite = _locked ? _lockedSprite : _unlockedSprite;

        _leftDoorRenderer.sprite = sprite;
        _rightDoorRenderer.sprite = sprite;
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        PlayerMovement_S player = collision.gameObject.GetComponentInParent<PlayerMovement_S>();
        if (player != null)
        {
            _playerIsNearby = true;
        }
    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        PlayerMovement_S player = collision.gameObject.GetComponentInParent<PlayerMovement_S>();
        if (player != null)
        {
            _playerIsNearby = false;
        }
    }


}
