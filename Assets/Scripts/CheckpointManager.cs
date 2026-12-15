using Unity.VisualScripting;
using UnityEngine;

public class CheckpointManager : MonoBehaviour
{
    [SerializeField] private Transform _player;

    private Checkpoint[] _checkpoints;
    private Checkpoint _activeCheckpoint;
    private Vector2 _respawnPoint;

    public Vector2 RespawnPoint => _respawnPoint;


    private static CheckpointManager _instance;
    public static CheckpointManager Instance => _instance;

    private void Awake()
    {
        if (_instance != null && _instance != this)
        {
            Destroy(gameObject);
            return;
        }
        _instance = this;

        _checkpoints = FindObjectsByType<Checkpoint>();

        foreach (Checkpoint checkpoint in _checkpoints)
        {
            checkpoint.Activated += SetCheckpoint;
        }
    }

    private void OnDestroy()
    {
        if (_instance != this) { return; }

        foreach (Checkpoint checkpoint in _checkpoints)
        {
            checkpoint.Activated -= SetCheckpoint;
        }
        _instance = null;
    }

    private void Start()
    {
        _respawnPoint = _player.position;
    }

    private void SetCheckpoint(Checkpoint checkpoint)
    {
        if (_activeCheckpoint == checkpoint) { return; }
        if (_activeCheckpoint != null) { _activeCheckpoint.Deactivate(); }
        
        _activeCheckpoint = checkpoint;
        _respawnPoint = _activeCheckpoint.SpawnPosition;
    }


}
