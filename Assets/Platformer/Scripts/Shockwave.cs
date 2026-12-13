using UnityEngine;

public class Shockwave : MonoBehaviour
{
    public Rigidbody2D RB;
    public SpriteRenderer SR;
    public float Speed = 8;

    public float Dir = 1;

    public float LeftX = -8;
    public float RightX = 8;

    void Start()
    {
        SR.flipX = Dir < 0;
    }

    void Update()
    {

        RB.linearVelocity = new Vector2(Speed * Dir, 0);

    
        if (transform.position.x < LeftX || transform.position.x > RightX)
        {
            Destroy(gameObject);
        }
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.gameObject.CompareTag("Player"))
        {
            other.gameObject.GetComponent<PlayerScript>().TakeDamage(1);
        }
    }
}
