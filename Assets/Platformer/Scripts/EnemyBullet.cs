using UnityEngine;

public class EnemyBullet : MonoBehaviour
{
    public Rigidbody2D RB;
    public float Speed = 10;
    public float LifeTime = 3;

    void Start()
    {

        RB.linearVelocity = transform.right * Speed;
        Destroy(gameObject, LifeTime);
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.gameObject.CompareTag("Player"))
        {
            PlayerScript player = other.gameObject.GetComponent<PlayerScript>();
      
            if (player.IsDashing)
            {
                return;
            }
            player.TakeDamage(1);
            Destroy(gameObject);
        }
     
        else if (other.gameObject.CompareTag("Ground"))
        {
            Destroy(gameObject);
        }
    }
}
