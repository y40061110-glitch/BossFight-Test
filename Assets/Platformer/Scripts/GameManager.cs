using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    //I can use a static variable to make this available
      //from anywhere in my code
    public static GameManager Me;

    //Links to the player and the boss
    public PlayerScript Player;
    public BossScript Boss;
    //Kept so EnemyScript still works
    public List<EnemyScript> AllEnemies;

    //What's happening: "Intro", "Fighting", "Win" or "Lose"
    public string State = "Intro";
    public float Timer = 2;
    //How long before the fight starts
    public float IntroTime = 2;

    //My music, one song per boss phase
    public AudioSource AS;
    public AudioClip Phase1Music;
    public AudioClip Phase2Music;
    public AudioClip Phase3Music;

    void Awake()
    {
        //Register myself first, before anyone else needs me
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

        //When the intro is over, start the fight
        if (State == "Intro" && Timer <= 0)
        {
            State = "Fighting";
        }
        //A short wait after winning or losing, then change scene
        else if (State == "Win" && Timer <= 0)
        {
            SceneManager.LoadScene("You Win");
        }
        else if (State == "Lose" && Timer <= 0)
        {
            SceneManager.LoadScene("You Lose");
        }

        //Press R any time to restart the fight
        if (Keyboard.current.rKey.wasPressedThisFrame)
        {
            SceneManager.LoadScene(SceneManager.GetActiveScene().name);
        }
    }

    //The boss calls this when it dies
    public void Win()
    {
        if (State != "Fighting") return;
        State = "Win";
        //Wait 1 second so the player can see the explosion
        Timer = 1;
    }

    //The player calls this when they die
    public void Lose()
    {
        if (State == "Win" || State == "Lose") return;
        State = "Lose";
        //Wait half a second, then show the You Lose screen
        Timer = 0.5f;
    }

    //Play the song for this boss phase
    public void SetPhaseMusic(int phase)
    {
        AudioClip clip = Phase1Music;
        if (phase == 2) clip = Phase2Music;
        else if (phase == 3) clip = Phase3Music;

        //If I don't have that song, keep the old one playing
        if (clip == null) return;
        AS.clip = clip;
        AS.loop = true;
        AS.Play();
    }
}
