using UnityEngine;
using System.Collections.Generic;
using System.Runtime.CompilerServices;

public class AttackEnemy : MonoBehaviour
{
    [SerializeField] private PlayerMovement_S _player;

    void Update()
    {
        if (_player.isAttacking)
        {
            _player.isAttacking = false;
            for (int i = 0; i < _player.enemies.Count; i++)
            {
                _player.enemies[i].TakeDamage(15);
            }
        }
    }

    private void OnTriggerStay2D(Collider2D collision)
    {
        EnemyController enemyController = collision.GetComponentInParent<EnemyController>();
        if (enemyController)
        {
            if (!_player.enemies.Contains(enemyController))
            {
                _player.enemies.Add(enemyController);
            }
            return;
        }
        //if (collision.GetComponent<>(Bullet) && _player.Parried)
        //{
        //  Destroy(collision.gameObject);
        //}
    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        EnemyController enemyController = collision.GetComponentInParent<EnemyController>();
        if (enemyController)
        {
            if (_player.enemies.Contains(enemyController))
            {
                _player.enemies.Remove(enemyController);
            }
            return;
        }
    }
}
