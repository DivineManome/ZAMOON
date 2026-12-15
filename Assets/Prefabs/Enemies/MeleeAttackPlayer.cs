using UnityEngine;
using System.Collections;

public class MeleeAttackPlayer : MonoBehaviour
{
    [SerializeField] private float _damage = 15f;
    private MainController _currentTarget = null;
    private void OnTriggerStay2D(Collider2D collision)
    {
        MainController mainController = collision.gameObject.GetComponentInParent<MainController>();
        if (mainController && _currentTarget == null)
        {
            BuddyController bc = collision.gameObject.GetComponentInParent<BuddyController>();
            PlayerMovement_S pc = collision.gameObject.GetComponentInParent<PlayerMovement_S>();
            if (bc && bc.buddyState == BuddyController.BuddyState.Attackable)
            {
                _currentTarget = bc;
                StartCoroutine(DealDamage(0.7f));
            }
            else if (pc)
            {
                _currentTarget = pc;
                StartCoroutine(DealDamage(0.7f));
            }
        }
    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.gameObject.GetComponentInParent<MainController>() == _currentTarget)
        {
            _currentTarget = null;
        }
    }

    IEnumerator DealDamage(float time)
    {
        yield return new WaitForSeconds(time);
        if (_currentTarget && !_currentTarget.CoolDown)
        {
            _currentTarget.TakeDamage(_damage);
        }
    }
}
