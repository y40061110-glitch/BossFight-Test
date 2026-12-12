using UnityEngine;

public class PlayerBullet : MonoBehaviour
{
    //My rigidbody
    public Rigidbody2D RB;
    //Who shot me (the shooter sets this)
    public PlayerShooter Shooter;
    //How fast I fly
    public float Speed = 15;
    //How much damage I deal
    public int Damage = 1;
    //How long I exist before I disappear on my own
    public float LifeTime = 2;

    void Start()
    {
        //Destroy myself after LifeTime seconds, even if I hit nothing
        Destroy(gameObject, LifeTime);
    }

    void Update()
    {
        //Just go flying in the direction I'm facing!
        RB.linearVelocity = transform.right * Speed;
    }

    //This gets called whenever I fly into another object
    private void OnTriggerEnter2D(Collider2D other)
    {
        //If I touch the player who shot me, ignore it
        if (other.gameObject.CompareTag("Player"))
        {
            return;
        }

        //Did I hit the boss? Hurt it and give my shooter energy
        BossScript boss = other.gameObject.GetComponent<BossScript>();
        if (boss != null)
        {
            boss.TakeDamage(Damage);
            if (Shooter != null)
            {
                Shooter.Energy += 1;
            }
            Destroy(gameObject);
            return;
        }

        //Did I hit a walking enemy? (check the object and its parents)
        EnemyScript enemy = other.gameObject.GetComponentInParent<EnemyScript>();
        if (enemy != null)
        {
            Destroy(enemy.gameObject);
            Destroy(gameObject);
            return;
        }

        //Fly through other triggers (enemy bullets, shockwaves, other bullets)
        if (other.isTrigger)
        {
            return;
        }

        //I hit something solid, so self destruct
        Destroy(gameObject);
    }
}
