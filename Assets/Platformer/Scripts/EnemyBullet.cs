using UnityEngine;

public class EnemyBullet : MonoBehaviour
{
    public Rigidbody2D RB;
    public float Speed = 10;
    public float LifeTime = 3;

    void Start()
    {
        //Fly the way the boss pointed me, and disappear after 3 seconds
        RB.linearVelocity = transform.right * Speed;
        Destroy(gameObject, LifeTime);
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.gameObject.CompareTag("Player"))
        {
            PlayerScript player = other.gameObject.GetComponent<PlayerScript>();
            //If they're dashing, I fly right through them
            if (player.IsDashing)
            {
                return;
            }
            player.TakeDamage(1);
            Destroy(gameObject);
        }
        //Walls and floors destroy me too
        else if (other.gameObject.CompareTag("Ground"))
        {
            Destroy(gameObject);
        }
    }
}
