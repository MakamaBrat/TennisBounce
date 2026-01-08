using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
public class UpVelocityLimiter : MonoBehaviour
{
    [Header("Jump Settings")]
    public float startForce = 5f;        // ��������� ����
    public float forceIncrease = 1f;     // ������� ����������� ������ ���
    public float maxUpVelocity = 12f;    // ������������ �������� �����

    private Rigidbody2D rb;
    private float currentForce;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        currentForce = startForce;
    }

    // ������� ������ ���, ����� ����� ���������� ������
    public void AddUpForce()
    {
        // ��������� �������
        rb.AddForce(Vector2.up * currentForce, ForceMode2D.Impulse);

        // ����������� ���� �� ��������� ���
        currentForce += forceIncrease;

        // ������������ �������� �����
        if (rb.linearVelocity.y > maxUpVelocity)
        {
            rb.linearVelocity = new Vector2(rb.linearVelocity.x, maxUpVelocity);
        }
    }
}
