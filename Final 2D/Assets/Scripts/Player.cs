
using System.Collections.Generic;
using UnityEngine;

public class Player : MonoBehaviour
{
    [SerializeField] private GameObject _kickLeft;
    [SerializeField] private GameObject _kickRight;
    [SerializeField] private GameController _gameController;
    [SerializeField] private Rigidbody2D _rigidbody;
    [SerializeField] private Animator _animator;
    [SerializeField] private SpriteRenderer _spriteRenderer;
    // Add member variables to store references to this GameObject's 
    //      Rigidbody, Animator, and SpriteRenderer.
    [SerializeField] private float _speed;
    [SerializeField] private float _jump;

    public Transform kickPoint;
    public float kickRadius = 0.6f;
    public float upwardLift = 2f;

    private bool _facingLeft;
    private bool _isGrounded;

    // ------------------------------------------------------------------------
    // Add a built-in UNITY METHOD that runs EVERY FRAME.
    //      Detect input to move player left/right, jump, and kick
    //      Change character facing with SpriteRenderer.flipX value
    //      Set animation parameters 

    private void Awake()
    {
        _rigidbody = GetComponent<Rigidbody2D>();
        _animator = GetComponent<Animator>();
        _spriteRenderer = GetComponent<SpriteRenderer>();
    }

    private void Update()
    {
        Debug.Log("Time Scale: " + Time.timeScale);
        float horizontal = 0.0f;

        if (Input.GetKey(KeyCode.A) || Input.GetKey(KeyCode.LeftArrow))
        {
            horizontal = -1.0f;
        }
        else if (Input.GetKey(KeyCode.D) || Input.GetKey(KeyCode.RightArrow))
        {
            horizontal = 1.0f;
        }

        _rigidbody.linearVelocity = new Vector2(horizontal * 5.0f, _rigidbody.linearVelocity.y);

        if (Input.GetKeyDown(KeyCode.D))
{
    Debug.Log("Horizontal: " + horizontal);
    Debug.Log("Velocity: " + _rigidbody.linearVelocity);
}
Debug.Log("Rigidbody Position: " + _rigidbody.position);

        if (horizontal < 0)
        {
            _spriteRenderer.flipX = true;
        }
        else if (horizontal > 0)
        {
            _spriteRenderer.flipX = false;
        }

        _animator.SetBool("walking", horizontal != 0);

        if (Input.GetKeyDown(KeyCode.W) || Input.GetKeyDown(KeyCode.UpArrow))
{
    Debug.Log("Jump key pressed!");
    Debug.Log("Is Grounded: " + _isGrounded);

    if (_isGrounded)
    {
        _rigidbody.linearVelocity = new Vector2(_rigidbody.linearVelocity.x, _jump);
        _isGrounded = false;

        Debug.Log("JUMP EXECUTED!");
    }
}

        if (_rigidbody.linearVelocity.y > 0.1f)
        {
            _animator.SetBool("jumping", true);
        }
        else
        {
            _animator.SetBool("jumping", false);
        }

        if (Input.GetKeyDown(KeyCode.Space))
        {
            Kick();
        }
    }

    // ------------------------------------------------------------------------
    private void Kick()
{
    _animator.SetBool("kicking", true);

    // Either activate left or right kick based on character facing
    if (_spriteRenderer.flipX)
    {
        _kickLeft.SetActive(true);
    }
    else
    {
        _kickRight.SetActive(true);
    }
}
    // ------------------------------------------------------------------------
    // Use a built-in Unity method to detect COLLISION.
    // Use this to avoid allowing the Player to double jump- they should
    //      collide with an object with the Ground tag before being able to
    //      jump again.

   private void OnCollisionEnter2D(Collision2D collision)
{
    Debug.Log("Player collided with: " + collision.gameObject.name);
    Debug.Log("Tag: " + collision.gameObject.tag);

    if (collision.gameObject.CompareTag("Ground"))
    {
        _isGrounded = true;
        Debug.Log("PLAYER IS GROUNDED!");
    }
}

    private void OnCollisionExit2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Ground"))
        {
            _isGrounded = false;
        }
    }
}
