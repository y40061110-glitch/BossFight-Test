using UnityEngine;
using UnityEngine.UI;

public class BossScript : MonoBehaviour
{
    //My components
    public SpriteRenderer SR;
    public Rigidbody2D RB;
    public ParticleSystem PS;
    public AudioSource AS;

    //The player I'm fighting
    public PlayerScript Player;

    //The prefabs my attacks spawn
    public EnemyBullet BulletPrefab;
    public TargetMarker MarkerPrefab;
    public Shockwave ShockwavePrefab;
    public Afterimage AfterimagePrefab;

    //What I look like once my armor breaks
    public Sprite BrokenSprite;
    //My health bar on screen (I can leave this empty)
    public Image HPBar;
    //The sound I make when I get hit
    public AudioClip HitSFX;

    //The edges of the arena
    public float LeftWallX = -8;
    public float RightWallX = 8;
    //How high I stand (I set this myself in Start)
    public float GroundY = 0;
    //How far below me the shockwaves appear
    public float ShockwaveOffsetY = -0.5f;
    //Where the end of my gun is, compared to my middle (when I face right)
    public Vector2 GunOffset = new Vector2(1.1f, 0.8f);
    //How high above the player's feet I aim (their position is at their feet)
    public float AimHeight = 0.55f;

    //My health and which phase I'm in
    public int MaxHP = 300;
    public int HP = 300;
    public int Phase = 1;

    //What am I doing? 0 = resting, 1 = warning, 2 = attacking
    public int State = 0;
    //Which attack did I pick?
    //1 = minigun, 2 = rockets, 3 = rush, 4 = slam, 5 = green dash punch
    public int Attack = 1;
    //Which part of my attack am I on?
    public int Step = 0;
    //How long until my next step
    public float Timer = 2;
    //How many shots I still have to fire
    public int ShotsLeft = 0;

    //How long I rest and warn
    public float RestTime = 1;
    public float WarnTime = 0.6f;
    //In phase 3 everything happens this many times faster
    public float SpeedMult = 1;

    //My movement stats
    public float RushSpeed = 14;
    public float JumpSpeed = 12;
    public float DashSpeed = 20;
    public float PunchRange = 2;
    //Where I'm moving to during my rush or dash
    public float TargetX = 0;
    //Counts down until I leave my next afterimage
    public float AfterimageTimer = 0;

    //My timers for being invincible and flashing white
    public float InvincibleTimer = 0;
    public float FlashTimer = 0;

    //My normal color (white = my picture's own colors)
    public Color BodyColor = Color.white;

    void Start()
    {
        HP = MaxHP;
        //Remember how high I stand, so I land back here after a slam
        GroundY = transform.position.y;
    }

    void Update()
    {
        //These timers always count down
        InvincibleTimer -= Time.deltaTime;
        FlashTimer -= Time.deltaTime;

        ShowColor();
        //Show my health on the health bar
        if (HPBar != null)
        {
            HPBar.fillAmount = (float)HP / MaxHP;
        }

        //If I'm dead, or the fight isn't on, don't do anything
        if (HP <= 0 || GameManager.Me.State != "Fighting")
        {
            return;
        }

        //Face the player (my picture faces right)
        if (Player.transform.position.x < transform.position.x)
            transform.localScale = new Vector3(-1, 1, 1);
        else
            transform.localScale = new Vector3(1, 1, 1);

        //In phase 3 my timer runs faster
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

    //I'm done resting, so pick an attack and warn the player
    public void PickAttack()
    {
        if (Phase == 1) Attack = Random.Range(1, 3); //1 or 2
        else if (Phase == 2) Attack = Random.Range(3, 6); //3, 4 or 5
        else Attack = Random.Range(1, 6); //Any of them

        State = 1;
        Timer = WarnTime;
        //My rush waits a little longer before it starts
        if (Attack == 3)
        {
            Timer = 0.8f;
        }
    }

    //I'm done warning, so get my attack ready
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
            //Rush to whichever wall is further from me
            float middle = (LeftWallX + RightWallX) / 2;
            if (transform.position.x < middle) TargetX = RightWallX - 1;
            else TargetX = LeftWallX + 1;
        }
        else if (Attack == 4)
        {
            //Jump up for 0.4 seconds
            Timer = 0.4f;
        }
        else
        {
            //Dash to the side of the player that's closer to me
            if (transform.position.x < Player.transform.position.x)
                TargetX = Player.transform.position.x - 1.5f;
            else
                TargetX = Player.transform.position.x + 1.5f;
            //But never into a wall
            TargetX = Mathf.Clamp(TargetX, LeftWallX + 1, RightWallX - 1);
        }
    }

    //This runs every frame while I'm attacking
    public void DoAttack()
    {
        if (Attack == 1 || Attack == 2)
        {
            //Wait between shots
            if (Timer > 0) return;

            //If I have no shots left, go rest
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
            //Once I reach the wall, I'm done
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

    //Jump up, crash down, and send shockwaves both ways
    public void Slam()
    {
        Vector3 pos = transform.position;

        //Step 0: going up
        if (Step == 0)
        {
            pos.y += JumpSpeed * SpeedMult * Time.deltaTime;
            if (Timer <= 0) Step = 1;
        }
        //Step 1: crashing down twice as fast
        else
        {
            pos.y -= JumpSpeed * 2 * SpeedMult * Time.deltaTime;
            //When I hit the ground. . .
            if (pos.y <= GroundY)
            {
                pos.y = GroundY;
                //Send one shockwave left and one right
                SpawnShockwave(-1);
                SpawnShockwave(1);
                EndAttack();
            }
        }

        transform.position = pos;
    }

    //Turn green, dash next to the player, flash red, then punch
    public void GreenDash()
    {
        //Step 0: dashing
        if (Step == 0)
        {
            //Leave an afterimage every 0.05 seconds
            AfterimageTimer -= Time.deltaTime;
            if (AfterimageTimer <= 0)
            {
                SpawnAfterimage();
                AfterimageTimer = 0.05f;
            }

            //When I arrive, start flashing red for 0.5 seconds
            if (MoveToTarget(DashSpeed))
            {
                Step = 1;
                Timer = 0.5f;
            }
        }
        //Step 1: flashing red, then punch
        else if (Timer <= 0)
        {
            //Measure to the player's middle, not their feet
            Vector3 target = Player.transform.position;
            target.y += AimHeight;
            //If the player is close enough, they get hit
            if (Vector2.Distance(transform.position, target) <= PunchRange)
            {
                Player.TakeDamage(1);
            }
            PS.Emit(10);
            EndAttack();
        }
    }

    //Move me toward TargetX. Tells me true once I've arrived
    public bool MoveToTarget(float speed)
    {
        Vector3 pos = transform.position;
        //MoveTowards moves me closer, but never past the target
        pos.x = Mathf.MoveTowards(pos.x, TargetX, speed * SpeedMult * Time.deltaTime);
        transform.position = pos;
        return pos.x == TargetX;
    }

    //My attack is over, so go rest
    public void EndAttack()
    {
        State = 0;
        Step = 0;
        Timer = RestTime;
    }

    //This function fires one bullet at the player
    public void ShootBullet()
    {
        //Start at the end of my gun (flip the offset if I'm facing left)
        Vector3 gunPos = transform.position;
        gunPos.x += GunOffset.x * transform.localScale.x;
        gunPos.y += GunOffset.y;
        //Aim at the player's middle, not their feet
        Vector3 target = Player.transform.position;
        target.y += AimHeight;
        //Which way is the player from my gun?
        Vector2 dir = target - gunPos;
        //Turn that direction into an angle
        float angle = Mathf.Atan2(dir.y, dir.x) * Mathf.Rad2Deg;
        Instantiate(BulletPrefab, gunPos, Quaternion.Euler(0, 0, angle));
    }

    //Spawn one shockwave going left (-1) or right (1)
    public void SpawnShockwave(float dir)
    {
        Vector3 pos = transform.position;
        pos.y += ShockwaveOffsetY;
        Shockwave s = Instantiate(ShockwavePrefab, pos, Quaternion.identity);
        s.Dir = dir;
        s.LeftX = LeftWallX;
        s.RightX = RightWallX;
    }

    //Leave a see-through copy of me behind
    public void SpawnAfterimage()
    {
        Afterimage a = Instantiate(AfterimagePrefab, transform.position, transform.rotation);
        a.SR.sprite = SR.sprite;
        a.transform.localScale = transform.localScale;
    }

    //This function picks my color
    public void ShowColor()
    {
        //Blink see-through when I get hit (a real white flash needs a special shader)
        if (FlashTimer > 0) SR.color = new Color(1, 1, 1, 0.4f);
        else if (InvincibleTimer > 0) SR.color = Color.gray;
        else if (State == 2 && Attack == 5 && Step == 0) SR.color = Color.green;
        else if (State == 2 && Attack == 5 && Step == 1) SR.color = Color.red;
        else if (State == 1) SR.color = Color.yellow;
        else SR.color = BodyColor;
    }

    //The player's bullets call this when they hit me
    public void TakeDamage(int damage)
    {
        //I can't get hurt if I'm invincible or already dead
        if (InvincibleTimer > 0 || HP <= 0)
        {
            return;
        }

        //My armor is broken in phase 3, so I take double damage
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

    //This function moves me to a new phase
    public void ChangePhase(int newPhase)
    {
        Phase = newPhase;
        //I'm invincible for 2 seconds, and I stop attacking
        InvincibleTimer = 2;
        State = 0;
        Step = 0;
        ShotsLeft = 0;
        Timer = 2;

        //If I was in the air, go back down
        Vector3 pos = transform.position;
        pos.y = GroundY;
        transform.position = pos;

        //Phase 3: my armor breaks and I get faster
        if (Phase == 3)
        {
            if (BrokenSprite != null) SR.sprite = BrokenSprite;
            SpeedMult = 1.5f;
        }

        //Change the music
        GameManager.Me.SetPhaseMusic(Phase);
    }

    //I explode and the player wins
    public void Die()
    {
        HP = 0;
        PS.Emit(40);
        SR.enabled = false;
        GameManager.Me.Win();
    }

    //Touching me hurts the player
    private void OnTriggerStay2D(Collider2D other)
    {
        if (HP > 0 && other.gameObject.CompareTag("Player"))
        {
            Player.TakeDamage(1);
        }
    }
}
