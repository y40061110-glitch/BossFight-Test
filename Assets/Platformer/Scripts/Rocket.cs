using UnityEngine;

public class Rocket : MonoBehaviour
{
    public Rigidbody2D RB;
    public TargetMarker Marker;
    public PlayerScript Player;
    public float Speed = 14;
    //How close the player has to be to get hurt
    public float Radius = 1.5f;

    void Update()
    {
        RB.linearVelocity = new Vector2(0, -Speed);
        //If I reached my marker, explode
        if (transform.position.y <= Marker.transform.position.y)
        {
            Explode();
        }
    }

    public void Explode()
    {
        if (Vector2.Distance(transform.position, Player.transform.position) <= Radius)
        {
            Player.TakeDamage(1);
        }
        Destroy(Marker.gameObject);
        Destroy(gameObject);
    }
}
