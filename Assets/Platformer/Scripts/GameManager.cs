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
    public AudioClip Phase2Music;
    public AudioClip Phase3Music;

    void Awake()
    {
        
        GameManager.Me = this;
    }

    void Start()
    {
        State = "Intro";
        Timer = IntroTime;
        SetPhaseMusic(1);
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
        //Wait 1 second so the player can see the explosion
        Timer = 1;
    }

    
    public void Lose()
    {
        if (State == "Win" || State == "Lose") return;
        State = "Lose";
        //Wait half a second, then show the You Lose screen
        Timer = 0.5f;
    }


    public void SetPhaseMusic(int phase)
    {
        AudioClip clip = Phase1Music;
        if (phase == 2) clip = Phase2Music;
        else if (phase == 3) clip = Phase3Music;

      
        if (clip == null) return;
        AS.clip = clip;
        AS.loop = true;
        AS.Play();
    }
}
