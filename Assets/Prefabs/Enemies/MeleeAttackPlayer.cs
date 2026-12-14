using UnityEngine;

public class MeleeAttackPlayer : MonoBehaviour
{
    [SerializeField] private float _damage = 15f;

    private void OnTriggerStay2D(Collider2D collision)
    {
        Debug.Log(collision);
        MainController mainController = collision.gameObject.GetComponentInParent<MainController>();
        if (mainController)
        {
            Debug.Log("He is in range");
            mainController.TakeDamage(_damage);
        }
    }
}
