using Unity.VectorGraphics;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

public class PlayerMovement : MonoBehaviour
{
    [Header("Input Actions")]
    [SerializeField] InputAction moveAction, jumpAction, shootAction;

    [SerializeField] float movementSpeed = 3.0f, jumpForce = 30.0f, velocityClamp = 3.0f;

    [SerializeField] bool grounded;

    Vector2 moveDirection;

    Rigidbody2D rbody;
    [Header("Projectile")]
    [SerializeField] GameObject projectilePrefab;
    private Animator anim;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        rbody = GetComponent<Rigidbody2D>();
        anim = GetComponent<Animator>();
    }

    // Update is called once per frame
    void Update()
    {
        moveDirection = moveAction.ReadValue<Vector2>();

        if (moveDirection.x > 0)
        {
            transform.localScale = new Vector3(1, 1, 1);
        }
        if (moveDirection.x < 0)
        {
            transform.localScale = new Vector3(-1, 1, 1);
        }

        if (jumpAction.WasPressedThisFrame() && grounded)
        {
            rbody.AddForce(new Vector2(0, jumpForce));
            grounded = false;
        }
        if (shootAction.WasPressedThisFrame())
        {
            Shoot();
        }

        anim.SetFloat("Speed", Mathf.Abs(moveDirection.x));
        anim.SetBool("IsJumping", !grounded);
    }

    private void FixedUpdate()
    {
        rbody.AddForce(new Vector2(moveDirection.x * movementSpeed, 0), ForceMode2D.Force);

        if (rbody.linearVelocityX > velocityClamp)
        {
            rbody.linearVelocityX = velocityClamp;
        }
        if (rbody.linearVelocityX < -velocityClamp)
        {
            rbody.linearVelocityX = -velocityClamp;
        }
    }

    private void OnEnable()
    {
        moveAction.Enable();
        jumpAction.Enable();
        shootAction.Enable();
    }

    private void OnDisable()
    {
        moveAction.Disable();
        jumpAction.Disable();
        shootAction.Disable();
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.contacts[0].point.y < transform.position.y - 0.49f)
        {
            grounded = true;
        }
        if (collision.gameObject.CompareTag("Spike") || collision.gameObject.CompareTag("EnemyEasy") || collision.gameObject.CompareTag("EnemyHard"))
        {
            Die();
        }
    }
    private void Shoot()
    {
        GameObject bulletObj = Instantiate(projectilePrefab, transform.position, transform.rotation);
        Projectile bullet = bulletObj.GetComponent<Projectile>();

        Vector2 shootDir = transform.localScale.x < 0 ? Vector2.left : Vector2.right;
        bullet.SetDirection(shootDir);
    }
    public void Die()
    {
        SceneManager.LoadScene("StartScreenPlatformer");
    }
}