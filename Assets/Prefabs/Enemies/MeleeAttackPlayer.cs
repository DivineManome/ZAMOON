using UnityEngine;

public class MeleeAttackPlayer : MonoBehaviour
{
    [SerializeField] private float _damage = 15f;

    private void OnTriggerStay2D(Collider2D collision)
    {
        Debug.Log("Player?");
        MainController mainController = collision.gameObject.GetComponentInParent<MainController>();
        if (mainController && !mainController.CoolDown)
        {
            mainController.TakeDamage(_damage);
        }
    }
}
