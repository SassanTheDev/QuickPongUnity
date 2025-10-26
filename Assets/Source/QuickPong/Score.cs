using TMPro;
using UnityEngine;

public class Score : MonoBehaviour
{
    public GameObject ball_obj;
    public float timer = 0f; // 5 seconds
    public GameObject scoreboard;
    public Ball ball;
    public TMP_Text player_text;
    public TMP_Text opponent_text;
    bool timerIsRunning = false;
    private void Start()
    { 
    
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (ball.rb.linearVelocity.x > 0)
        {
            int previous_num = int.Parse(player_text.text) + 1;

            player_text.text = previous_num.ToString();
            scoreboard.SetActive(true);
            timer = 2f;
            timerIsRunning = true;
        }
        else
        {
            int previous_num = int.Parse(opponent_text.text) + 1;

            opponent_text.text = previous_num.ToString();
            scoreboard.SetActive(true);
            timer = 2f;
            timerIsRunning = true;
        }

        

    }
    
    private void Update()
    {
        if (timerIsRunning) // Example for a countdown timer
        {
            if (timer > 0)
            {
                timer -= Time.deltaTime;
            }
            else
            {
                timer = 0;
                timerIsRunning = false;
                scoreboard.SetActive(false);
                ball_obj.transform.position = new Vector3(0, 0, 0);
            }
        }
    }

}
