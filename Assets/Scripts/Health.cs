using System;
using UnityEngine;

public class Health : MonoBehaviour
{
    [SerializeField] private int maxHealth = 100;
    [SerializeField] private string hurtTriggerName = "Hurt";
    [SerializeField] private string dieTriggerName = "Die";

    public event Action<int, int> OnHealthChanged;
    public event Action<Health> OnDied;

    private int currentHealth;
    private Animator animator;
    private bool isDead;

    public int MaxHealth => maxHealth;
    public int CurrentHealth => currentHealth;
    public bool IsDead => isDead;

    private void Awake()
    {
        currentHealth = Mathf.Max(0, maxHealth);
        animator = GetComponent<Animator>();
    }

    private void Start()
    {
        // Notify listeners (like health bars) of initial health after Awake runs
        OnHealthChanged?.Invoke(currentHealth, maxHealth);
    }

    public void TakeDamage(int damage)
    {
        if (isDead || damage <= 0) return;

        currentHealth = Mathf.Max(0, currentHealth - damage);
        Debug.Log($"{name} health is now {currentHealth}/{maxHealth}");
        OnHealthChanged?.Invoke(currentHealth, maxHealth);

        if (currentHealth == 0)
        {
            isDead = true;

            if (animator != null && !string.IsNullOrEmpty(dieTriggerName))
            {
                animator.SetTrigger(dieTriggerName);
            }

            PlayerController player = GetComponent<PlayerController>();
            if (player != null)
            {
                player.Die();
            }

            EnemyController enemy = GetComponent<EnemyController>();
            if (enemy != null)
            {
                enemy.Die();
            }

            OnDied?.Invoke(this);
        }
        else if (animator != null && !string.IsNullOrEmpty(hurtTriggerName))
        {
            animator.SetTrigger(hurtTriggerName);
        }
    }
}