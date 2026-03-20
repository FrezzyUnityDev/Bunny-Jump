using UnityEngine;

public class PlayerController : MonoBehaviour
{
    [SerializeField] 
    private float _jumpForce = 14f;
    
    [SerializeField] 
    private float _moveSpeed = 6f;
    
    [SerializeField] 
    private SpriteRenderer _spriteRenderer;

    private Rigidbody2D _rigidbody;

    private void Awake()
    {
        _rigidbody = GetComponent<Rigidbody2D>();
    }

    private void Update()
    {
        Move();
    }

    private void Move()
    {
        var input = Input.GetAxis("Horizontal");

        _rigidbody.linearVelocity = new Vector2(input * _moveSpeed, _rigidbody.linearVelocity.y);

        if (input > 0.01f)
            _spriteRenderer.flipX = true;
        else if (input < -0.01f)
            _spriteRenderer.flipX = false;
    }

    public void Jump()
    {
        _rigidbody.linearVelocity = new Vector2(_rigidbody.linearVelocity.x, _jumpForce);
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Platform") && _rigidbody.linearVelocity.y <= 0)
            Jump();
    }
}