using System.Reflection.Metadata.Ecma335;
using Unity.VisualScripting;
using UnityEngine;

public class InRangeOfBuddy : MonoBehaviour
{
    [SerializeField] private BuddyController buddyController;
    [SerializeField] private CircleCollider2D trigger;
    private EnemyController currentEnemy = null;
    private GameObject currentTarget = null;

    private void Update()
    {
        if (buddyController.buddyState == BuddyController.BuddyState.Traveled || buddyController.buddyState == BuddyController.BuddyState.OnPlayer || (currentEnemy && currentEnemy.Health <= 0))
        {
            currentEnemy = null;
            buddyController.AttackLocation = gameObject.transform.position;
        }
        else if (buddyController.buddyState == BuddyController.BuddyState.Attackable)
        {
            if (currentEnemy != null)
            {
                buddyController.AttackEnemy(currentTarget);
            }  
        }
    }

    private void OnTriggerStay2D(Collider2D collision)
    {
        PlayerMovement_S playerController = collision.GetComponentInParent<PlayerMovement_S>();
        if (buddyController.SetGetHealth <= 0)
        {
            if (playerController)
            {
                buddyController.ReviveCanvas.enabled = true;
            }
            currentEnemy = null;
            return;
        }
        if (buddyController.buddyState == BuddyController.BuddyState.Attackable)
        {
            EnemyController enemyController = collision.GetComponentInParent<EnemyController>();
            //Debug.Log("Current Enemy: " + currentEnemy);
            //Debug.Log("Enemy Controller: " + enemyController);
            //Debug.Log("What its touching: " + collision);
            if (currentEnemy == null && enemyController != null && enemyController.Health > 0)
            {
                currentEnemy = enemyController;
                buddyController.MoveToEnemy(collision.gameObject);
                if (enemyController is BossHandler boss && boss.CurrentAttackState == BossHandler.AttackState.Jump)
                {
                     currentTarget = collision.gameObject;
                }
                else
                {
                    currentTarget = enemyController.gameObject;
                }
            }
        }
    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        PlayerMovement_S playerController = collision.GetComponentInParent<PlayerMovement_S>();
        if (buddyController.SetGetHealth <= 0)
        {
            if (playerController)
            {
                buddyController.ReviveCanvas.enabled = false;
            }
            currentEnemy = null;
            return;
        }
        EnemyController enemyController = collision.GetComponentInParent<EnemyController>();
        if (buddyController.buddyState == BuddyController.BuddyState.Attackable)
        {
            if (currentEnemy == enemyController)
            {
                buddyController.MoveToEnemy(collision.gameObject);
            }
        }
    }
}