using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{

    public static GameManager Me;

       public PlayerScript Player;
    public BossScript Boss;


    public string State = "Intro";
    public float Timer = 2;
    public float IntroTime = 2;

    public AudioSource AS;
    public AudioClip Phase1Music;

    void Awake()
    {
        
        GameManager.Me = this;
    }

    void Start()
    {
        State = "Intro";
        Timer = IntroTime;
        if (Phase1Music != null)
        {
            AS.clip = Phase1Music;
            AS.loop = true;
            AS.Play();
        }
    }

    void Update()
    {
        Timer -= Time.deltaTime;

        if (State == "Intro" && Timer <= 0)
        {
            State = "Fighting";
        }
        else if (State == "Win" && Timer <= 0)
        {
            SceneManager.LoadScene("You Win");
        }
        else if (State == "Lose" && Timer <= 0)
        {
            SceneManager.LoadScene("You Lose");
        }


        if (Keyboard.current.rKey.wasPressedThisFrame)
        {
            SceneManager.LoadScene(SceneManager.GetActiveScene().name);
        }
    }


    public void Win()
    {
        if (State != "Fighting") return;
        State = "Win";
     
        Timer = 1;
    }

    
    public void Lose()
    {
        if (State == "Win" || State == "Lose") return;
        State = "Lose";
    
        Timer = 0.5f;
    }
}
