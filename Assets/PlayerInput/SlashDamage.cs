using UnityEngine;
using System.Collections;

public class SlashDamage : MonoBehaviour
{
    private PlayerMovement_S _player;
    private float _timer = 2.0f;

    void Start()
    {
        _player = GetComponent<SlashDirection>().Player;
    }

    void Update()
    {
        if (_timer <= 0f)
        {
            Destroy(gameObject);
        }
        else
        {
            _timer -= Time.deltaTime;
        }
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        EnemyController enemyController = collision.GetComponentInParent<EnemyController>();
        if (enemyController)
        {
            Debug.Log("enemy hit");
            if (_player.enemyCanvas.enabled != true && _player.enemies.Count <= 0)
            {
                _player.SetEnemyCanvasUp(enemyController);
            }
            enemyController.TakeDamage(_player.Attack);
            Destroy(gameObject);
        }
    }
}