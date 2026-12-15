using UnityEngine;

public class SlashDirection : MonoBehaviour
{
    private Rigidbody2D rb;
    private SpriteRenderer mySprite;

    [SerializeField] private Sprite[] sprites;

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        mySprite = GetComponent<SpriteRenderer>();
    }

    public void Initialize(Vector2 velocity)
    {
        rb.linearVelocity = velocity;
        if (Mathf.Abs(velocity.x) >= Mathf.Abs(velocity.y))
        {
            if (velocity.x > 0)
            {
                mySprite.sprite = sprites[0];
            }
            else
            {
                mySprite.sprite = sprites[1];
            }
        }
        else
        {
            if (velocity.y > 0)
            {
                mySprite.sprite = sprites[2];
            }
            else if (velocity.y < 0)
            {
                mySprite.sprite = sprites[3];
            }
            else
            {
                mySprite.sprite = sprites[1];
            }
        }
    }
}
