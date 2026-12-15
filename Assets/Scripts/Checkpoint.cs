using System;
using UnityEngine;

public class Checkpoint : MonoBehaviour
{
    [SerializeField] private Transform _spawnPosition;

    private SpriteRenderer _spriteRenderer;

    public Vector3 SpawnPosition => _spawnPosition.position;

    public event Action<Checkpoint> Activated; // event that checkpoint manager is listening for

    private void Awake()
    {
        _spriteRenderer = GetComponentInChildren<SpriteRenderer>();
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        PlayerMovement_S player = collision.gameObject.GetComponentInParent<PlayerMovement_S>();
        if (player != null)
        {
            Activate();
        }
    }

    private void Activate()
    {
        _spriteRenderer.color = Color.green;
        Activated?.Invoke(this); // this tells checkpoint manager to set this checkpoint as the active one
    }

    public void Deactivate()
    {
        _spriteRenderer.color = Color.white;
    }

}
