using UnityEngine;

public class Shockwave : MonoBehaviour
{
    public Rigidbody2D RB;
    public SpriteRenderer SR;
    public float Speed = 8;
    //-1 means I go left, 1 means I go right (the boss sets this)
    public float Dir = 1;
    //The arena walls (the boss sets these)
    public float LeftX = -8;
    public float RightX = 8;

    void Start()
    {
        //Face the way I'm going
        SR.flipX = Dir < 0;
    }

    void Update()
    {
        //Slide along the ground
        RB.linearVelocity = new Vector2(Speed * Dir, 0);

        //When I reach a wall, disappear
        if (transform.position.x < LeftX || transform.position.x > RightX)
        {
            Destroy(gameObject);
        }
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        //If I touch the player, hurt them (I keep going)
        if (other.gameObject.CompareTag("Player"))
        {
            other.gameObject.GetComponent<PlayerScript>().TakeDamage(1);
        }
    }
}
