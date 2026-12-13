using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

public class PlayerScript : MonoBehaviour
{
    public Rigidbody2D RB;
    public Collider2D Coll;
    public ParticleSystem PS;
    public AudioSource AS;
    public Animator Anim;
    public SpriteRenderer SR;


   
    public float Speed = 5;
    public float JumpPower = 10;
    public float Gravity = 3;

    public float DashSpeed = 15;
    public float DashTime = 0.2f;
    public float DashCooldown = 0.6f;

    public bool OnGround = false;
    public bool FacingLeft = false;
    public bool IsDashing = false;

    
    public int GroundCount = 0;

    public float dashTimer = 0;
    public float dashCooldownTimer = 0;

    public int HP = 3;
    public float InvincibleTimer = 0;

    public AudioClip JumpSFX;
    //The sound I make when I get hurt
    public AudioClip HurtSFX;

    void Start()
    {
        
        RB.gravityScale = Gravity;
    }

    void Update()
    {
        
        Anim.SetFloat("Speed", Mathf.Abs(RB.linearVelocity.x));
        Anim.SetBool("OnGround", OnGround);
        Anim.SetBool("Shooting", Keyboard.current.jKey.isPressed);

        //If the fight is over, I can't move anymore
        if (GameManager.Me.State == "Win" || GameManager.Me.State == "Lose")
        {
            //If I was in the middle of a dash, stop it
            if (IsDashing) EndDash();
            //Stop going left or right, but keep falling if I'm in the air
            RB.linearVelocity = new Vector2(0, RB.linearVelocity.y);
            Anim.SetBool("Shooting", false);
            return;
        }

        if (InvincibleTimer > 0)
        {
            InvincibleTimer -= Time.deltaTime;
            if (InvincibleTimer > 0) SR.color = new Color(1, 1, 1, 0.5f);
            else SR.color = Color.white;
        }

        
        dashCooldownTimer -= Time.deltaTime;

    
        if (IsDashing)
        {
        
            dashTimer -= Time.deltaTime;
            if (dashTimer <= 0)
            {
                EndDash();
            }
            return;
        }

        Vector2 vel = RB.linearVelocity;

    
        if (Keyboard.current.dKey.isPressed)
        {
            vel.x = Speed;
            FacingLeft = false;
        }
        else if (Keyboard.current.aKey.isPressed)
        {
            vel.x = -Speed;
            FacingLeft = true;
        }

        else
        {
            vel.x = 0;
        }

        if (Keyboard.current.spaceKey.wasPressedThisFrame && CanJump())
        {
            vel.y = JumpPower;
       
            PS.Emit(5);
           
            AS.PlayOneShot(JumpSFX);
        }

       
        if (Keyboard.current.spaceKey.wasReleasedThisFrame && vel.y > 0)
        {
            vel.y = vel.y / 2;
        }

        
        RB.linearVelocity = vel;
        
        SR.flipX = FacingLeft;

      
        if (Keyboard.current.leftShiftKey.wasPressedThisFrame || Keyboard.current.rightShiftKey.wasPressedThisFrame)
        {
            if (dashCooldownTimer <= 0)
            {
                StartDash();
            }
        }

     
       
    }

    
    public bool CanJump()
    {
        return OnGround;
    }

    public void TakeDamage(int damage)
    {
        
        if (IsDashing || InvincibleTimer > 0)
        {
            return;
        }
        HP -= damage;
        InvincibleTimer = 1.5f;
        if (HurtSFX != null)
        {
            AS.PlayOneShot(HurtSFX);
        }
       
        if (HP <= 0)
        {
            GameManager.Me.Lose();
        }
    }

   
    public void StartDash()
    {
        IsDashing = true;
      
        dashTimer = DashTime;
        dashCooldownTimer = DashCooldown;
    
        RB.gravityScale = 0;
       
        if (FacingLeft)
        {
            RB.linearVelocity = new Vector2(-DashSpeed, 0);
        }
        else
        {
            RB.linearVelocity = new Vector2(DashSpeed, 0);
        }
        
        PS.Emit(3);
    }

   
    public void EndDash()
    {
        IsDashing = false;
     
        RB.gravityScale = Gravity;
   
        RB.linearVelocity = new Vector2(0, 0);
    }

        private void OnCollisionEnter2D(Collision2D other)
    {
        
        if (other.gameObject.CompareTag("Ground"))
        {
            GroundCount++;
            OnGround = true;
        }
    }

   
    private void OnCollisionExit2D(Collision2D other)
    {
     
        if (other.gameObject.CompareTag("Ground"))
        {
            GroundCount--;

            if (GroundCount <= 0)
            {
                GroundCount = 0;
                OnGround = false;
            }
        }
    }
}
