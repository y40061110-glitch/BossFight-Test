using UnityEngine;

public class Afterimage : MonoBehaviour
{
    public SpriteRenderer SR;
    //How long I take to fade away
    public float FadeTime = 0.3f;
    public float Timer = 0.3f;

    void Start()
    {
        Timer = FadeTime;
    }

    void Update()
    {
        Timer -= Time.deltaTime;
        //Get more see-through as my timer runs out
        Color c = Color.green;
        c.a = 0.5f * Timer / FadeTime;
        SR.color = c;

        if (Timer <= 0)
        {
            Destroy(gameObject);
        }
    }
}
