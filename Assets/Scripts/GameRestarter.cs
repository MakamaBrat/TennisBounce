using UnityEngine;

public class GameRestarter : MonoBehaviour
{
    public Transform spawnPoint;
    public Transform ball;

    public Transform plStart;
    public Transform pl;

    private void OnEnable()
    {
        ball.transform.position = spawnPoint.position;
        pl.transform.position = plStart.transform.position;
    }
}
