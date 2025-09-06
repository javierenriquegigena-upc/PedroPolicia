using UnityEngine;

public class playerMoviment : MonoBehaviour
{
    public float jumpForce;
    public float speed;
    public LayerMask groundLayer;
    private Rigidbody2D _rigidbody2D;
    public float _horizontalDirection;
    private bool _isGrounded;
    private SpriteRenderer _spriteRenderer;
    [SerializeField] private Animator _animator;

    public float groundCheckRadius;
    public Transform groundcheckPosition;
    void Start()
    {
        _rigidbody2D = GetComponent<Rigidbody2D>();
        _spriteRenderer = GetComponent<SpriteRenderer>();
    }

   
    void Update()
    {
        _horizontalDirection = Input.GetAxisRaw("Horizontal");

        //transform.position = new Vector2(transform.position.x + horizontalDirection * speed * Time.deltaTime, transform.position.y);
        _rigidbody2D.linearVelocityX = _horizontalDirection * speed;

        if (_horizontalDirection < 0)
        {
            _spriteRenderer.flipX = true;
        }
        if (_horizontalDirection > 0)
        {
            _spriteRenderer.flipX = false;
        }

        if (Physics2D.OverlapCircle(groundcheckPosition.position, groundCheckRadius, groundLayer))
        {
            _isGrounded = true;
        }
        else
        {
            _isGrounded = false;
        }

        if (Input.GetKeyDown(KeyCode.Space) && _isGrounded)
        {
            _rigidbody2D.AddForceY(jumpForce, ForceMode2D.Impulse);
        }
        controlarAnimaciones();
    }

    private void controlarAnimaciones()
    {
        _animator.SetFloat("velocidadHorizontal", Mathf.Abs(_rigidbody2D.linearVelocityX));
        _animator.SetFloat("velocidadVertical", Mathf.Sign(_rigidbody2D.linearVelocityY));
        _animator.SetBool("enSuelo", _isGrounded);
    }

    private void OnDrawGizmos()//esto es para ver el circulo colicionador
    {
        Gizmos.DrawWireSphere(groundcheckPosition.position, groundCheckRadius);
    }
}
