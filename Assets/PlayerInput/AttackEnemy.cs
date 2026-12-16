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
                Debug.Log(_player.enemies[i] + " is damaged");
                _player.enemies[i].TakeDamage(_player.Attack);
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
                Debug.Log("Add boss");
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
        if (enemyController && enemyController is not BossHandler)
        {
            if (_player.enemies.Contains(enemyController))
            {
                _player.enemies.Remove(enemyController);
            }
            return;
        }
    }
}
