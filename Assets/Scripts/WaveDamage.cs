using UnityEngine;

public class WaveDamage : MonoBehaviour
{
    private void OnTriggerEnter2D(Collider2D collision)
    {
        MainController targetLookingAt = collision.gameObject.GetComponentInParent<MainController>();
        if (targetLookingAt != null)
        {
            BuddyController bc = collision.gameObject.GetComponentInParent<BuddyController>();
            PlayerMovement_S pc = collision.gameObject.GetComponentInParent<PlayerMovement_S>();
            if (bc)
            {
                bc.TakeDamage(15);
            }
            if (pc && !pc.IsDashing)
            {
                pc.Stunned(15,2);
            }
        }
    }
}
