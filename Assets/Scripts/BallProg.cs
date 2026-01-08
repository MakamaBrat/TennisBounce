using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
public class BallProg : MonoBehaviour
{
    public MenuTravel menuTravel;

    [Header("Side Push Settings")]
    public float sideForce = 1.5f; // сила отклонения в сторону

    private Rigidbody2D rb;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        // маленький рандом влево / вправо
        float randomSide = Random.Range(-sideForce, sideForce);
        rb.AddForce(new Vector2(randomSide, 0f), ForceMode2D.Impulse);

        if (collision.gameObject.CompareTag("GameOver"))
        {
            menuTravel.makeMenu(3);
        }
    }
}
