using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

public class PlayerShooter : MonoBehaviour
{
    //A link to my PlayerScript, so I know which way I'm facing
    public PlayerScript Player;

    //The bullets I spawn
    public PlayerBullet BulletPrefab;
    public SpecialBullet SpecialPrefab;

    //How long I wait between shots while holding J
    public float FireRate = 0.15f;
    //How far in front of me the bullet appears
    public float GunDistance = 0.6f;
    //How high up the bullet appears (my position is at my feet)
    public float GunHeight = 0.55f;

    //Counts down until I can shoot again
    public float shootTimer = 0;

    //My energy for the special attack. Each hit on the boss adds 1
    public float Energy = 0;
    public float MaxEnergy = 20;
    //My energy bar on screen (I can leave this empty)
    public Image EnergyBar;

    //My shooting sound
    public AudioSource AS;
    public AudioClip ShootSFX;

    void Update()
    {
        //The shoot timer always counts down in real time
        shootTimer -= Time.deltaTime;

        //Energy can't go over the max
        if (Energy > MaxEnergy)
        {
            Energy = MaxEnergy;
        }
        //Show my energy on the energy bar
        if (EnergyBar != null)
        {
            EnergyBar.fillAmount = Energy / MaxEnergy;
        }

        //I can't shoot after the fight is over
        if (GameManager.Me.State == "Win" || GameManager.Me.State == "Lose")
        {
            return;
        }

        //I can't shoot while I'm stunned or dashing
        if (Player.Stunned > 0 || Player.IsDashing)
        {
            return;
        }

        //If I hold J and my gun is ready, shoot
        if (Keyboard.current.jKey.isPressed && shootTimer <= 0)
        {
            Shoot();
            //Reset the timer so I have to wait before the next shot
            shootTimer = FireRate;
        }

        //If I press I with full energy, fire my special
        if (Keyboard.current.iKey.wasPressedThisFrame && Energy >= MaxEnergy)
        {
            Instantiate(SpecialPrefab, GetSpawnPos(), GetRotation());
            Energy = 0;
        }
    }

    //This function spawns one bullet in front of me
    public void Shoot()
    {
        PlayerBullet b = Instantiate(BulletPrefab, GetSpawnPos(), GetRotation());
        //Tell the bullet who shot it, so it can give me energy
        b.Shooter = this;

        //Play my shooting sound (only if I gave it one)
        if (ShootSFX != null)
        {
            AS.PlayOneShot(ShootSFX);
        }
    }

    //Where my bullets appear: just in front of me
    public Vector3 GetSpawnPos()
    {
        Vector3 spawnPos = transform.position;
        //Lift it up from my feet to my middle
        spawnPos.y += GunHeight;
        if (Player.FacingLeft) spawnPos.x -= GunDistance;
        else spawnPos.x += GunDistance;
        return spawnPos;
    }

    //Which way my bullets point: 0 = right, 180 = left
    public Quaternion GetRotation()
    {
        if (Player.FacingLeft) return Quaternion.Euler(0, 0, 180);
        return Quaternion.Euler(0, 0, 0);
    }
}
