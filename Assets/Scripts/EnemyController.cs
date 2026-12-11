using System.Collections;
using UnityEngine;

public class EnemyController : MonoBehaviour
{
    [Header("Target & Movement")]
    [SerializeField] private Transform playerTarget;
    [SerializeField] private float moveSpeed = 3f;
    [SerializeField] private float stoppingDistance = 1.0f;
    [Tooltip("Check if the enemy sprite art faces LEFT when localScale.x == 1.")]
    [SerializeField] private bool spriteFacesLeftByDefault = true;
    [SerializeField] private float baseScale = 1.5f;
    [SerializeField] private Transform spawnPoint;
    
    [Header("Combat")]
    [SerializeField] private float attackCooldown = 2f;
    [SerializeField] private Collider2D attackHitbox;
    [SerializeField] private float attackActiveDuration = 0.2f;

    [Header("Enemy Type")]
    [SerializeField] private bool randomizeTypeOnStart = true;
    [SerializeField] private bool isStrongEnemy;
    [SerializeField] private int normalDamage = 30;
    [SerializeField] private int strongDamage = 60;
    [SerializeField] private float strongScaleMultiplier = 1.5f;
    [SerializeField] private Color strongEnemyTint = new Color(0.35f, 0.95f, 0.35f, 1f);

    [Header("Death Blink")]
    [SerializeField] private float blinkDuration = 1f;
    [SerializeField] private float blinkInterval = 0.1f;
    [SerializeField] private bool destroyAfterBlink = true;
    
    private Rigidbody2D rb;
    private Animator animator;
    private Health health;
    private PunchHitbox attackHitboxScript;
    private SpriteRenderer spriteRenderer;
    private float nextAttackTime;
    private bool isDead;
    private float desiredMoveX;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        animator = GetComponent<Animator>();
        health = GetComponent<Health>();
        spriteRenderer = GetComponentInChildren<SpriteRenderer>();

        if (attackHitbox != null)
        {
            attackHitboxScript = attackHitbox.GetComponent<PunchHitbox>();
            attackHitbox.enabled = false;
        }

        if (playerTarget == null)
        {
            PlayerController player = FindFirstObjectByType<PlayerController>();
            if (player != null)
            {
                playerTarget = player.transform;
            }
        }
        if (spawnPoint != null)
        {
            transform.position = spawnPoint.position;
        }
        ConfigureEnemyType();
        ApplyHitboxDamage();
        ApplyEnemyScale();
    }

    private float GetCurrentScale()
    {
        float safeBase = Mathf.Max(0.1f, baseScale);
        float safeMultiplier = Mathf.Max(1f, strongScaleMultiplier);
        return isStrongEnemy ? safeBase * safeMultiplier : safeBase;
    }

    private void ApplyEnemyScale()
    {
        float currentScale = GetCurrentScale();
        float signX = transform.localScale.x < 0f ? -1f : 1f;
        transform.localScale = new Vector3(signX * currentScale, currentScale, 1f);
    }

    private void ConfigureEnemyType()
    {
        if (randomizeTypeOnStart)
        {
            isStrongEnemy = Random.value < 0.5f;
        }

        if (spriteRenderer != null)
        {
            spriteRenderer.color = isStrongEnemy ? strongEnemyTint : Color.white;
        }
    }

    private void ApplyHitboxDamage()
    {
        if (attackHitboxScript != null)
        {
            int chosenDamage = isStrongEnemy ? strongDamage : normalDamage;
            attackHitboxScript.SetDamage(chosenDamage);
        }
    }

    private void Update()
    {
        if (isDead || playerTarget == null)
        {
            desiredMoveX = 0f;
            if (animator != null)
            {
                animator.SetFloat("Speed", 0f);
            }
            return;
        }

        float currentScale = GetCurrentScale();
        float deltaX = playerTarget.position.x - transform.position.x;
        float distanceX = Mathf.Abs(deltaX);

        // Face toward the player while preserving enemy size
        if (Mathf.Abs(deltaX) > 0.05f)
        {
            bool faceRight = deltaX > 0f;
            float facingSign = spriteFacesLeftByDefault
                ? (faceRight ? -1f : 1f)
                : (faceRight ? 1f : -1f);

            transform.localScale = new Vector3(facingSign * currentScale, currentScale, 1f);
        }

        // Chase if outside stoppingDistance; otherwise hold position and attack
        if (distanceX > stoppingDistance)
        {
            desiredMoveX = Mathf.Sign(deltaX);
        }
        else
        {
            desiredMoveX = 0f;

            if (Time.time >= nextAttackTime)
            {
                nextAttackTime = Time.time + attackCooldown;
                if (animator != null)
                {
                    animator.SetTrigger("Attack");
                }
                if (attackHitbox != null)
                {
                    StartCoroutine(ActivateAttackHitbox());
                }
            }
        }

        if (animator != null)
        {
            animator.SetFloat("Speed", Mathf.Abs(desiredMoveX) * moveSpeed);
        }
    }

    private void FixedUpdate()
    {
        if (isDead)
        {
            rb.linearVelocity = new Vector2(0f, rb.linearVelocity.y);
            return;
        }

        rb.linearVelocity = new Vector2(desiredMoveX * moveSpeed, rb.linearVelocity.y);
    }

    private IEnumerator ActivateAttackHitbox()
    {
        if (attackHitbox == null) yield break;

        if (attackHitboxScript != null)
        {
            attackHitboxScript.ResetSwing();
        }

        attackHitbox.enabled = true;
        yield return new WaitForSeconds(attackActiveDuration);
        attackHitbox.enabled = false;
    }

    public void Die()
    {
        if (isDead) return;

        isDead = true;
        desiredMoveX = 0f;
        rb.linearVelocity = new Vector2(0f, rb.linearVelocity.y);

        if (attackHitbox != null)
        {
            attackHitbox.enabled = false;
        }

        if (animator != null)
        {
            animator.SetFloat("Speed", 0f);
            animator.SetTrigger("Die");
        }

        StartCoroutine(DeathBlinkRoutine());
    }

    private IEnumerator DeathBlinkRoutine()
    {
        if (spriteRenderer == null)
        {
            if (destroyAfterBlink) Destroy(gameObject);
            else gameObject.SetActive(false);
            yield break;
        }

        float elapsed = 0f;
        float interval = Mathf.Max(0.02f, blinkInterval);
        bool visible = true;

        while (elapsed < blinkDuration)
        {
            visible = !visible;
            spriteRenderer.enabled = visible;

            float waitTime = Mathf.Min(interval, blinkDuration - elapsed);
            yield return new WaitForSeconds(waitTime);
            elapsed += waitTime;
        }

        spriteRenderer.enabled = true;

        if (destroyAfterBlink)
        {
            Destroy(gameObject);
        }
        else
        {
            gameObject.SetActive(false);
        }
    }
}