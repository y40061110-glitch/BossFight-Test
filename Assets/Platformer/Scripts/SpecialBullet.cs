using UnityEngine;

public class SpecialBullet : MonoBehaviour
{
    public Rigidbody2D RB;
    //Bigger and faster than a normal bullet
    public float Speed = 20;
    public int Damage = 30;
    public float LifeTime = 2;

    void Start()
    {
        //Fly the way I'm facing, and disappear after 2 seconds
        RB.linearVelocity = transform.right * Speed;
        Destroy(gameObject, LifeTime);
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        //Ignore the player who shot me
        if (other.gameObject.CompareTag("Player"))
        {
            return;
        }

        //If I hit the boss, deal my big damage
        BossScript boss = other.gameObject.GetComponent<BossScript>();
        if (boss != null)
        {
            boss.TakeDamage(Damage);
            Destroy(gameObject);
            return;
        }

        //Fly through other triggers
        if (other.isTrigger)
        {
            return;
        }

        //I hit a wall, so self destruct
        Destroy(gameObject);
    }
}
