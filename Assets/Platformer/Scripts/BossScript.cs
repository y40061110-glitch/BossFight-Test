using UnityEngine;
using UnityEngine.UI;

public class BossScript : MonoBehaviour
{

    public SpriteRenderer SR;
    public Rigidbody2D RB;
    public ParticleSystem PS;
    public AudioSource AS;


    public PlayerScript Player;

    
    public EnemyBullet BulletPrefab;
    public TargetMarker MarkerPrefab;
    public Shockwave ShockwavePrefab;
    public Afterimage AfterimagePrefab;

  


    public Sprite BrokenSprite;

    public Image HPBar;

    public AudioClip HitSFX;


    public float LeftWallX = -8;
    public float RightWallX = 8;

    public float GroundY = 0;
   
    public float ShockwaveOffsetY = -0.5f;

    public Vector2 GunOffset = new Vector2(1.1f, 0.8f);

    public float AimHeight = 0.55f;


    public float MaxHP = 300;
    public float HP = 300;
    public int Phase = 1;


    public int State = 0;

    public int Attack = 1;

    public int Step = 0;

    public float Timer = 2;

    public int ShotsLeft = 0;


    public float RestTime = 1;
    public float WarnTime = 0.6f;
 
    public float SpeedMult = 1;


    public float RushSpeed = 14;
    public float JumpSpeed = 12;
    public float DashSpeed = 20;
    public float PunchRange = 2;
   
    public float TargetX = 0;

    public float AfterimageTimer = 0;


    public float InvincibleTimer = 0;
    public float FlashTimer = 0;

   
    public Color BodyColor = Color.white;

    void Start()
    {
        HP = MaxHP;
     
        GroundY = transform.position.y;
    }

    void Update()
    {
   
        InvincibleTimer -= Time.deltaTime;
        FlashTimer -= Time.deltaTime;

        ShowColor();

        if (HPBar != null)
        {
            HPBar.fillAmount = (float)HP / MaxHP;
        }

    
        if (HP <= 0 || GameManager.Me.State != "Fighting")
        {
            return;
        }

       
        if (Player.transform.position.x < transform.position.x)
            transform.localScale = new Vector3(-1, 1, 1);
        else
            transform.localScale = new Vector3(1, 1, 1);

    
        Timer -= Time.deltaTime * SpeedMult;

        if (State == 0)
        {
            if (Timer <= 0) PickAttack();
        }
        else if (State == 1)
        {
            if (Timer <= 0) StartAttack();
        }
        else
        {
            DoAttack();
        }
    }


    public void PickAttack()
    {
        if (Phase == 1) Attack = Random.Range(1, 3); 
        else if (Phase == 2) Attack = Random.Range(3, 6); 
        else Attack = Random.Range(1, 6); 

        State = 1;
        Timer = WarnTime;
     
        if (Attack == 3)
        {
            Timer = 0.8f;
        }
    }

   
    public void StartAttack()
    {
        State = 2;
        Step = 0;
        Timer = 0;

        if (Attack == 1)
        {
            ShotsLeft = 10;
        }
        else if (Attack == 2)
        {
            ShotsLeft = 3;
        }
        else if (Attack == 3)
        {
           
            float middle = (LeftWallX + RightWallX) / 2;
            if (transform.position.x < middle) TargetX = RightWallX - 1;
            else TargetX = LeftWallX + 1;
        }
        else if (Attack == 4)
        {
           
            Timer = 0.4f;
        }
        else
        {
         
            if (transform.position.x < Player.transform.position.x)
                TargetX = Player.transform.position.x - 1.5f;
            else
                TargetX = Player.transform.position.x + 1.5f;
         
            TargetX = Mathf.Clamp(TargetX, LeftWallX + 1, RightWallX - 1);
        }
    }

   
    public void DoAttack()
    {
        if (Attack == 1 || Attack == 2)
        {
            
            if (Timer > 0) return;

         
            if (ShotsLeft <= 0)
            {
                EndAttack();
                return;
            }

            ShotsLeft--;
            if (Attack == 1)
            {
                ShootBullet();
                Timer = 0.12f;
            }
            else
            {
                TargetMarker m = Instantiate(MarkerPrefab, Player.transform.position, Quaternion.identity);
                m.Player = Player;
                Timer = 0.7f;
            }
        }
        else if (Attack == 3)
        {
         
            if (MoveToTarget(RushSpeed))
            {
                EndAttack();
            }
        }
        else if (Attack == 4)
        {
            Slam();
        }
        else
        {
            GreenDash();
        }
    }

  
    public void Slam()
    {
        Vector3 pos = transform.position;

        
        if (Step == 0)
        {
            pos.y += JumpSpeed * SpeedMult * Time.deltaTime;
            if (Timer <= 0) Step = 1;
        }

        else
        {
            pos.y -= JumpSpeed * 2 * SpeedMult * Time.deltaTime;
       
            if (pos.y <= GroundY)
            {
                pos.y = GroundY;
             
                SpawnShockwave(-1);
                SpawnShockwave(1);
                EndAttack();
            }
        }

        transform.position = pos;
    }


    public void GreenDash()
    {
    
        if (Step == 0)
        {
       
            AfterimageTimer -= Time.deltaTime;
            if (AfterimageTimer <= 0)
            {
                SpawnAfterimage();
                AfterimageTimer = 0.05f;
            }

        
            if (MoveToTarget(DashSpeed))
            {
                Step = 1;
                Timer = 0.5f;
            }
        }
       
        else if (Timer <= 0)
        {
          
            Vector3 target = Player.transform.position;
            target.y += AimHeight;
           
            if (Vector2.Distance(transform.position, target) <= PunchRange)
            {
                Player.TakeDamage(1);
            }
            PS.Emit(10);
            EndAttack();
        }
    }

    
    public bool MoveToTarget(float speed)
    {
        Vector3 pos = transform.position;
   
        pos.x = Mathf.MoveTowards(pos.x, TargetX, speed * SpeedMult * Time.deltaTime);
        transform.position = pos;
        return pos.x == TargetX;
    }


    public void EndAttack()
    {
        State = 0;
        Step = 0;
        Timer = RestTime;
    }

  
    public void ShootBullet()
    {
      
        Vector3 gunPos = transform.position;
        gunPos.x += GunOffset.x * transform.localScale.x;
        gunPos.y += GunOffset.y;
      
        Vector3 target = Player.transform.position;
        target.y += AimHeight;
   
        Vector2 dir = target - gunPos;
     
        float angle = Mathf.Atan2(dir.y, dir.x) * Mathf.Rad2Deg;
        Instantiate(BulletPrefab, gunPos, Quaternion.Euler(0, 0, angle));
    }


    public void SpawnShockwave(float dir)
    {
        Vector3 pos = transform.position;
        pos.y += ShockwaveOffsetY;
        Shockwave s = Instantiate(ShockwavePrefab, pos, Quaternion.identity);
        s.Dir = dir;
        s.LeftX = LeftWallX;
        s.RightX = RightWallX;
    }

    
    public void SpawnAfterimage()
    {
        Afterimage a = Instantiate(AfterimagePrefab, transform.position, transform.rotation);
        a.SR.sprite = SR.sprite;
        a.transform.localScale = transform.localScale;
    }

  
    public void ShowColor()
    {

        if (FlashTimer > 0) SR.color = Color.cyan;
       
        else if (Attack == 5 && Step == 1) SR.color = Color.red;
      
        else if (State == 1) SR.color = Color.yellow;
      
        else SR.color = BodyColor;
    }

    public void TakeDamage(float damage)
    {
      
        if (InvincibleTimer > 0 || HP <= 0)
        {
            return;
        }

        if (Phase == 3)
        {
            damage = damage * 2;
        }
        HP -= damage;
        FlashTimer = 0.1f;
        if (HitSFX != null)
        {
            AS.PlayOneShot(HitSFX);
        }

        if (HP <= 0) Die();
        else if (Phase == 1 && HP <= 200) ChangePhase(2);
        else if (Phase == 2 && HP <= 100) ChangePhase(3);
    }


    public void ChangePhase(int newPhase)
    {
        Phase = newPhase;
  
        InvincibleTimer = 2;
        State = 0;
        Step = 0;
        ShotsLeft = 0;
        Timer = 2;


        Vector3 pos = transform.position;
        pos.y = GroundY;
        transform.position = pos;

  
        if (Phase == 3)
        {
            if (BrokenSprite != null) SR.sprite = BrokenSprite;
            SpeedMult = 1.5f;
        }

  
        GameManager.Me.SetPhaseMusic(Phase);
    }

    
    public void Die()
    {
        HP = 0;
        PS.Emit(40);
        SR.enabled = false;
        GameManager.Me.Win();
    }

    private void OnTriggerStay2D(Collider2D other)
    {
        if (HP > 0 && other.gameObject.CompareTag("Player"))
        {
            Player.TakeDamage(1);
        }
    }
}
