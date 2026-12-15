using UnityEngine;

public class CollideWithAttackablePlayer : MonoBehaviour
{
    private EnemyController enemyController;
    private MainController currentTarget = null;

    void Awake()
    {
        enemyController = GetComponentInParent<EnemyController>();
    }

    private void Update()
    {
        if (currentTarget != null && currentTarget.CurrentHealth > 0)
        {
            enemyController.player = currentTarget.gameObject.transform;
        }
        else
        {
            enemyController.player = null;
        }
    }

    private void OnTriggerStay2D(Collider2D collision)
    {
        MainController targetLookingAt = collision.GetComponentInParent<MainController>();
        if (currentTarget == null)
        {
            BuddyController bc = collision.GetComponentInParent<BuddyController>();
            if (bc)
            {
                if (bc.buddyState == BuddyController.BuddyState.Traveled || bc.buddyState == BuddyController.BuddyState.Attackable)
                {
                    Debug.Log("Buddy set as current target");
                    currentTarget = targetLookingAt;
                }
            }
            else if (!bc)
            {
                currentTarget = targetLookingAt;
            }
        }
    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        if (currentTarget == collision.gameObject.GetComponentInParent<MainController>())
        {
            currentTarget = null;
        }
    }
}