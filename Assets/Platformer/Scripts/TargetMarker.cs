using UnityEngine;

public class TargetMarker : MonoBehaviour
{
    public Rocket RocketPrefab;
    public PlayerScript Player;
    public float Timer = 1;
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
            Rocket r = Instantiate(RocketPrefab, pos, Quaternion.identity);
            r.Marker = this;
            r.Player = Player;
        }
    }
}
