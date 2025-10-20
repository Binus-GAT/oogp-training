using UnityEngine;

public class Movement : MonoBehaviour
{
    // properties
    [SerializeField] private float speed;

    // components
    private Rigidbody2D rb2d;

    private void Awake()
    {
        rb2d = GetComponent<Rigidbody2D>();
    }

    private void Update()
    {
        DebuggingUI.Instance.SetText($"MOVEMENT");
        DebuggingUI.Instance.SetText($"Linear Velocity: {rb2d.linearVelocity}");
        DebuggingUI.Instance.SetText($"Speed: {speed}");
    }

    public void SetDirection(Vector2 direction)
    {
        rb2d.linearVelocity = direction.normalized * speed;
    }
}
