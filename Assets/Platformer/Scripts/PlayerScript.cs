using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

public class PlayerScript : MonoBehaviour
{
    //These are the player's components
    //I like to make variables for all my components even if I'm not sure I'll use them
    public SpriteRenderer SR;
    public Rigidbody2D RB;
    public Collider2D Coll;
    public ParticleSystem PS;
    public AudioSource AS;
    public Animator Anim;

    //My personal stats
    public float Speed = 5;
    public float JumpPower = 10;
    public float Gravity = 3;

    //My dash stats
    public float DashSpeed = 15;
    //How long one dash lasts
    public float DashTime = 0.2f;
    //How long I have to wait before I can dash again
    public float DashCooldown = 0.6f;

    //Variables I use to track my state
    public bool OnGround = false;
    public bool FacingLeft = false;
    //If this is over 0, I'm stunned and can't move
    public float Stunned = 0;
    //Am I dashing right now?
    public bool IsDashing = false;

    //How many ground objects am I touching right now?
    public int GroundCount = 0;

    //Timers for my dash
    public float dashTimer = 0;
    public float dashCooldownTimer = 0;

    //My health, and how long I'm still invincible
    public int HP = 3;
    public float InvincibleTimer = 0;

    //My sound effects
    public AudioClip JumpSFX;
    //The sound I make when I get hurt
    public AudioClip HurtSFX;

    void Start()
    {
        //Set our rigidbody's gravity to match our stats
        RB.gravityScale = Gravity;
    }

    void Update()
    {
        //Tell my Animator what I'm doing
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

        //If I was just hit, I'm see-through until I can be hurt again
        if (InvincibleTimer > 0)
        {
            InvincibleTimer -= Time.deltaTime;
            if (InvincibleTimer > 0) SR.color = new Color(1, 1, 1, 0.5f);
            else SR.color = Color.white;
        }

        //The dash cooldown always counts down in real time
        dashCooldownTimer -= Time.deltaTime;

        //If I'm dashing. . .
        if (IsDashing)
        {
            //Make my dash timer go down
            dashTimer -= Time.deltaTime;
            //If the dash time is over, stop dashing
            if (dashTimer <= 0)
            {
                EndDash();
            }
            //Don't run any of the code below while I'm dashing
            return;
        }

        //If I'm stunned. . .
        if (Stunned > 0)
        {
            //Make my stun timer go down
            Stunned -= Time.deltaTime;
            //If I'm still stunned, change my appearance
            if (Stunned > 0)
                SR.color = Color.gray;
            else //But if enough time passed, make me not stunned-looking
                SR.color = Color.white;
            //Don't run any of the code below, because I'm stunned
            return;
        }

        //I'll use this variable to track the movement I want
        //By default, I move like I moved last frame
        Vector2 vel = RB.linearVelocity;

        //If I hold D, move right
        if (Keyboard.current.dKey.isPressed)
        {
            vel.x = Speed;
            FacingLeft = false;
        }
        //If I hold A, move left
        else if (Keyboard.current.aKey.isPressed)
        {
            vel.x = -Speed;
            FacingLeft = true;
        }
        //If I hold neither, come to a stop
        else
        {
            vel.x = 0;
        }

        //If I hit Space and I'm on the ground, jump
        if (Keyboard.current.spaceKey.wasPressedThisFrame && CanJump())
        {
            vel.y = JumpPower;
            //Emit 5 dust cloud particles
            PS.Emit(5);
            //Play my jump sound
            AS.PlayOneShot(JumpSFX);
        }

        //If I let go of Space while still going up, cut my jump short
        if (Keyboard.current.spaceKey.wasReleasedThisFrame && vel.y > 0)
        {
            vel.y = vel.y / 2;
        }

        //Here I actually feed the Rigidbody the movement I want
        RB.linearVelocity = vel;
        //Use my FacingLeft variable to make my sprite face the right way
        SR.flipX = FacingLeft;

        //If I hit Shift and my dash is ready, dash
        if (Keyboard.current.leftShiftKey.wasPressedThisFrame || Keyboard.current.rightShiftKey.wasPressedThisFrame)
        {
            if (dashCooldownTimer <= 0)
            {
                StartDash();
            }
        }

        //If I fall off the bottom of the screen, I lose
        if (transform.position.y < -8)
        {
            GameManager.Me.Lose();
        }
    }

    //I use this function to check if I can jump or not
    public bool CanJump()
    {
        return OnGround;
    }

    //Anything that hurts me calls this
    public void TakeDamage(int damage)
    {
        //I can't get hurt while dashing or invincible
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
        //If I'm out of HP, tell the GameManager I lost
        if (HP <= 0)
        {
            GameManager.Me.Lose();
        }
    }

    //This function starts my dash
    public void StartDash()
    {
        IsDashing = true;
        //Reset both dash timers
        dashTimer = DashTime;
        dashCooldownTimer = DashCooldown;
        //Turn off gravity so I dash in a straight line
        RB.gravityScale = 0;
        //Dash in the direction I'm facing
        if (FacingLeft)
        {
            RB.linearVelocity = new Vector2(-DashSpeed, 0);
        }
        else
        {
            RB.linearVelocity = new Vector2(DashSpeed, 0);
        }
        //Emit a few dust particles
        PS.Emit(3);
    }

    //This function ends my dash
    public void EndDash()
    {
        IsDashing = false;
        //Turn gravity back on
        RB.gravityScale = Gravity;
        //Stop moving
        RB.linearVelocity = new Vector2(0, 0);
    }

    //This gets called whenever I bump into another object
    private void OnCollisionEnter2D(Collision2D other)
    {
        //If what I hit has the Ground tag, count it
        if (other.gameObject.CompareTag("Ground"))
        {
            GroundCount++;
            OnGround = true;
        }

        //While dashing I can't get knocked back, so stop here
        if (IsDashing)
        {
            return;
        }

        //If what I hit was an enemy. . .
        EnemyScript es = other.gameObject.GetComponent<EnemyScript>();
        if (es != null)
        {
            //Set me to be stunned
            Stunned = 0.75f;
            //Pick a direction to throw me in
            Vector2 vel = new Vector2(5, 5);
            //If the monster's to my right, throw me left
            if (other.transform.position.x > transform.position.x)
                vel.x *= -1;
            //And toss me
            RB.AddForce(vel, ForceMode2D.Impulse);
        }
    }

    //This gets called whenever I stop touching another object
    private void OnCollisionExit2D(Collision2D other)
    {
        //If I stopped touching a ground object, count down
        if (other.gameObject.CompareTag("Ground"))
        {
            GroundCount--;
            //Only when I'm touching NO ground at all, I'm in the air
            if (GroundCount <= 0)
            {
                GroundCount = 0;
                OnGround = false;
            }
        }
    }
}
