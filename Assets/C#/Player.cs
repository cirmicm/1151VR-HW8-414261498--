using UnityEngine;
using UnityEngine.SceneManagement;

[RequireComponent(typeof(Rigidbody2D))]
public class PlayerController : MonoBehaviour
{
    [Header("移動與跳躍")]
    public float moveSpeed = 6f;
    public float jumpForce = 12f;

    [Header("地面偵測（避免空中無限跳）")]
    public Transform groundCheck;
    public float groundCheckRadius = 0.2f;
    public LayerMask groundLayer;

    [Header("場景名稱")]
    public string clearSceneName = "ClearScene";

    private Rigidbody2D rb;
    private Animator anim;
    private float moveInput;
    private bool isGrounded;

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        anim = GetComponent<Animator>();
    }

    void Update()
    {
        // 左右方向鍵移動
        moveInput = Input.GetAxisRaw("Horizontal");

        // 依左右方向翻轉（localScale.x = ±1）
        float scaleX = Mathf.Abs(transform.localScale.x);

        if (moveInput > 0.01f)
            transform.localScale = new Vector3(scaleX, transform.localScale.y, transform.localScale.z);
        else if (moveInput < -0.01f)
            transform.localScale = new Vector3(-scaleX, transform.localScale.y, transform.localScale.z);
            
        // 地面偵測
        if (groundCheck != null)
        {
            isGrounded = Physics2D.OverlapCircle(groundCheck.position, groundCheckRadius, groundLayer);
        }

        // Space 鍵跳躍（使用 AddForce）
        if (Input.GetKeyDown(KeyCode.Space) && isGrounded)
        {
            rb.linearVelocity = new Vector2(rb.linearVelocity.x, 0f);
            rb.AddForce(Vector2.up * jumpForce, ForceMode2D.Impulse);
        }

        // Animator 參數（若 Controller 有設定 Speed 或 IsWalking）
        if (anim != null)
        {
            anim.SetFloat("Speed", Mathf.Abs(moveInput));
        }
    }

    void FixedUpdate()
    {
        rb.linearVelocity = new Vector2(moveInput * moveSpeed, rb.linearVelocity.y);
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Finish") || other.name.Contains("Flag"))
        {
            SceneManager.LoadScene(clearSceneName);
        }
    }

    void OnDrawGizmosSelected()
    {
        if (groundCheck == null) return;
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(groundCheck.position, groundCheckRadius);
    }
}