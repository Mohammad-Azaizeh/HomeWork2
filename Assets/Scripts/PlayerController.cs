using UnityEngine;
using UnityEngine.InputSystem;
using System.Collections;

public class PlayerController : MonoBehaviour
{
    [Header("Movement Settings")]
    [SerializeField] private float speed = 5f;

    [Header("Shooting Settings")]
    [SerializeField] private GameObject Bullet;
    [SerializeField] private float bulletSpeed = 10f;
    [SerializeField] private float fireRate = 0.3f;

    public GameObject BulletPosition;

    private float directionX;
    private float directionY;
    private Rigidbody2D rb;
    private Animator animator;
    private SpriteRenderer sprite;
    private InputSystem inputActions;
    private bool canShoot = true;

    private void Awake()
    {
        inputActions = new InputSystem();
    }

    private void OnEnable()
    {
        inputActions.Player.Enable();
        inputActions.Player.Move.performed += OnMovePerformed;
        inputActions.Player.Move.canceled += OnMoveCanceled;
        inputActions.Player.Shoot.performed += OnShootPerformed;
        GameEvents.OnGameOver += OnGameOver;
    }

    private void OnDisable()
    {
        inputActions.Player.Disable();
        inputActions.Player.Move.performed -= OnMovePerformed;
        inputActions.Player.Move.canceled -= OnMoveCanceled;
        inputActions.Player.Shoot.performed -= OnShootPerformed;
        GameEvents.OnGameOver -= OnGameOver;
    }

    private void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        animator = GetComponent<Animator>();
        sprite = GetComponent<SpriteRenderer>();
    }

    private void FixedUpdate()
    {
        if (rb != null)
        {
            rb.linearVelocity = new Vector2(directionX * speed, directionY * speed);
        }
    }

    private void Update()
    {
        HandleMovementAnimations();
    }

    private void OnMovePerformed(InputAction.CallbackContext ctx)
    {
        Vector2 movement = ctx.ReadValue<Vector2>();
        directionX = movement.x;
        directionY = movement.y;
    }

    private void OnMoveCanceled(InputAction.CallbackContext ctx)
    {
        directionX = 0f;
        directionY = 0f;
    }

    private void OnShootPerformed(InputAction.CallbackContext ctx)
    {
        if (ctx.performed && canShoot)
        {
            StartCoroutine(Shoot());
        }
    }

    private IEnumerator Shoot()
    {
        canShoot = false;

        GameObject bullet1 = Instantiate(Bullet, BulletPosition.transform.position, Quaternion.identity);

        Rigidbody2D bulletRb = bullet1.GetComponent<Rigidbody2D>();
        if (bulletRb != null)
        {
            bulletRb.linearVelocity = Vector2.up * bulletSpeed;
        }

        yield return new WaitForSeconds(fireRate);
        canShoot = true;
    }

    private void HandleMovementAnimations()
    {
        if (animator)
        {
            animator.SetFloat("Speed", Mathf.Abs(rb.linearVelocity.x));
        }
        if (sprite && directionX != 0)
        {
            sprite.flipX = directionX > 0; 
        }
    }
    private void OnCollisionEnter2D(Collision2D collision)
    {
       
        if (collision.gameObject.CompareTag("Object"))
        {  
            if (GameManager.Instance != null)
            {
                GameManager.Instance.LoseLife();
            }

            
            Destroy(collision.gameObject);
        }
    }

    private void OnGameOver()
    {
        gameObject.SetActive(false);
    }
}