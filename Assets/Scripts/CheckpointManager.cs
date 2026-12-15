using UnityEngine;

public class CheckpointManager : MonoBehaviour
{
    [SerializeField] private Transform _player;

    private Checkpoint[] _checkpoints;
    private Checkpoint _activeCheckpoint;
    private Vector2 _respawnPoint;

    public Vector2 RespawnPoint => _respawnPoint;

    private void Awake()
    {
        _checkpoints = FindObjectsByType<Checkpoint>();

        foreach (Checkpoint checkpoint in _checkpoints)
        {
            checkpoint.Activated += SetCheckpoint;
        }
    }

    private void OnDestroy()
    {
        foreach (Checkpoint checkpoint in _checkpoints)
        {
            checkpoint.Activated -= SetCheckpoint;
        }
    }

    private void Start()
    {
        _respawnPoint = _player.position;
    }

    private void SetCheckpoint(Checkpoint checkpoint)
    {
        if (_activeCheckpoint != null) { _activeCheckpoint.Deactivate(); }
        
        _activeCheckpoint = checkpoint;
        _respawnPoint = _activeCheckpoint.SpawnPosition;
    }


}
