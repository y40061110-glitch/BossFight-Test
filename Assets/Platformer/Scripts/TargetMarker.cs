using UnityEngine;

public class TargetMarker : MonoBehaviour
{
    public Rocket RocketPrefab;
    public PlayerScript Player;
    //How long until the rocket appears
    public float Timer = 1;
    //How high above me it appears
    public float Height = 8;
    public bool Fired = false;

    void Update()
    {
        Timer -= Time.deltaTime;
        if (Timer <= 0 && !Fired)
        {
            Fired = true;
            Vector3 pos = transform.position;
            pos.y += Height;
            //Spawn the rocket and tell it who I am
            Rocket r = Instantiate(RocketPrefab, pos, Quaternion.identity);
            r.Marker = this;
            r.Player = Player;
        }
    }
}
