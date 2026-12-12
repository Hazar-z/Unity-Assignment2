using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerController : MonoBehaviour
{
    [Header("Movement")]
    [SerializeField] private float moveSpeed = 5f;

    [Header("Combat")]
    [SerializeField] private Collider2D punchHitbox;
    [SerializeField] private float attackActiveDuration = 0.2f;
    [SerializeField] private float attackCooldown = 0.4f;
    [SerializeField] private float visualScale = 1.5f;

    private Rigidbody2D rb;
    private Animator animator;
    private PunchHitbox punchHitboxScript;
    private float moveInput;
    private float nextAttackTime;
    private bool isDead;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        animator = GetComponent<Animator>();
        transform.localScale = new Vector3(-visualScale, visualScale, 1f);

        if (punchHitbox != null)
        {
            punchHitboxScript = punchHitbox.GetComponent<PunchHitbox>();
            punchHitbox.enabled = false;
        }
    }
    private void Start()
    {
        IgnoreEnemyBodyCollisions();
    }

    public void IgnoreEnemyBodyCollisions()
    {
        Collider2D[] playerColliders = GetComponents<Collider2D>();
        EnemyController[] enemies = FindObjectsByType<EnemyController>(FindObjectsSortMode.None);

        foreach (Collider2D pCol in playerColliders)
        {
            if (pCol == null || pCol.isTrigger) continue;

            foreach (EnemyController enemy in enemies)
            {
                if (enemy == null) continue;

                Collider2D[] enemyColliders = enemy.GetComponents<Collider2D>();
                foreach (Collider2D eCol in enemyColliders)
                {
                    if (eCol == null || eCol.isTrigger) continue;
                    Physics2D.IgnoreCollision(pCol, eCol, true);
                }
            }
        }
    }
    private void Update()
    {
        if (isDead)
        {
            moveInput = 0f;
            animator.SetFloat("Speed", 0f);
            return;
        }

        moveInput = ReadHorizontalInput();

        // Flip character by localScale.x so child PunchHitbox flips with Player
        // note to self: Sprite art faces LEFT when localScale.x == 1
        if (moveInput > 0.01f)
        {
            transform.localScale = new Vector3(-visualScale, visualScale, 1f); // Face right
        }
        else if (moveInput < -0.01f)
        {
            transform.localScale = new Vector3(visualScale, visualScale, 1f); // Face left
        }

        // Update Animator Speed parameter using absolute horizontal speed
        float currentSpeed = Mathf.Abs(moveInput) * moveSpeed;
        animator.SetFloat("Speed", currentSpeed);

        // Trigger punch on Left Click or J
        if (AttackPressedThisFrame() && Time.time >= nextAttackTime)
        {
            nextAttackTime = Time.time + attackCooldown;
            animator.SetTrigger("Attack");
            StartCoroutine(ActivatePunchHitbox());
        }
    }

    private float ReadHorizontalInput()
    {
        var keyboard = Keyboard.current;
        if (keyboard == null) return 0f;

        float left = (keyboard.aKey.isPressed || keyboard.leftArrowKey.isPressed) ? -1f : 0f;
        float right = (keyboard.dKey.isPressed || keyboard.rightArrowKey.isPressed) ? 1f : 0f;
        return left + right;
    }

    private bool AttackPressedThisFrame()
    {
        var mouse = Mouse.current;
        var keyboard = Keyboard.current;

        bool mouseAttack = mouse != null && mouse.leftButton.wasPressedThisFrame;
        bool keyAttack = keyboard != null && keyboard.jKey.wasPressedThisFrame;
        return mouseAttack || keyAttack;
    }

    private void FixedUpdate()
    {
        if (isDead)
        {
            rb.linearVelocity = new Vector2(0f, rb.linearVelocity.y);
            return;
        }

        // Preserve vertical velocity (like gravity) while setting horizontal run speed
        rb.linearVelocity = new Vector2(moveInput * moveSpeed, rb.linearVelocity.y);
    }

    private IEnumerator ActivatePunchHitbox()
    {
        if (punchHitbox == null) yield break;

        if (punchHitboxScript != null)
        {
            punchHitboxScript.ResetSwing();
        }
        
        punchHitbox.enabled = true;
        yield return new WaitForSeconds(attackActiveDuration);
        punchHitbox.enabled = false;
    }

    public void Die()
    {
        if (isDead) return;

        isDead = true;
        moveInput = 0f;
        rb.linearVelocity = new Vector2(0f, rb.linearVelocity.y);

        if (punchHitbox != null)
        {
            punchHitbox.enabled = false;
        }

        animator.SetFloat("Speed", 0f);
        animator.SetTrigger("Die");
    }
}