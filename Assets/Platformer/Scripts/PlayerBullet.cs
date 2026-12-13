using UnityEngine;

public class PlayerBullet : MonoBehaviour
{
  
    public Rigidbody2D RB;
   
    public PlayerShooter Shooter;

    public float Speed = 15;

    public float Damage = 1.5f;

    public float LifeTime = 2;

    void Start()
    {
   
        Destroy(gameObject, LifeTime);
    }

    void Update()
    {
     
        RB.linearVelocity = transform.right * Speed;
    }

 
    private void OnTriggerEnter2D(Collider2D other)
    {
   
        if (other.gameObject.CompareTag("Player"))
        {
            return;
        }

    
        if (other.gameObject.CompareTag("Boss"))
        {
            GameManager.Me.Boss.TakeDamage(Damage);
            if (Shooter != null)
            {
                Shooter.Energy += 1;
            }
            Destroy(gameObject);
            return;
        }
       
    
        
        if (other.isTrigger)
        {
            return;
        }

        Destroy(gameObject);
    }
}
