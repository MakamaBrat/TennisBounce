using UnityEngine;

public class PlayerProg : MonoBehaviour
{
   
    public ScoreManager snowCounter;
    public AudioSource ballsound;
    public AudioSource badSound;
 
    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.tag == "Ball")
        {
            ballsound.Play();
            snowCounter.AddScore(1);

        }
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.tag == "Ball")
        {
            ballsound.Play();
            snowCounter.AddScore(1);

        }



    }
}
