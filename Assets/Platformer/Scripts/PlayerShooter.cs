using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerShooter : MonoBehaviour
{
    public PlayerScript Player;
    public PlayerBullet BulletPrefab;


    public float FireRate = 0.15f;
    public float GunDistance = 0.6f;
    public float GunHeight = 0.55f;

    public float shootTimer = 0;

    public AudioSource AS;
    public AudioClip ShootSFX;

    void Update()
    {
    
        shootTimer -= Time.deltaTime;

        //I can't shoot after the fight is over
        if (GameManager.Me.State == "Win" || GameManager.Me.State == "Lose")
        {
            return;
        }

        if (Player.IsDashing)
        {
            return;
        }

    
        if (Keyboard.current.jKey.isPressed && shootTimer <= 0)
        {
            Shoot();
            
            shootTimer = FireRate;
        }
    }

 
    public void Shoot()
    {
        Instantiate(BulletPrefab, GetSpawnPos(), GetRotation());

     
        if (ShootSFX != null)
        {
            AS.PlayOneShot(ShootSFX);
        }
    }

  

    public Vector3 GetSpawnPos()
    {
        Vector3 spawnPos = transform.position;
        spawnPos.y += GunHeight;
        if (Player.FacingLeft) spawnPos.x -= GunDistance;
        else spawnPos.x += GunDistance;
        return spawnPos;
    }


    public Quaternion GetRotation()
    {
        if (Player.FacingLeft) return Quaternion.Euler(0, 0, 180);
        return Quaternion.Euler(0, 0, 0);
    }
}
