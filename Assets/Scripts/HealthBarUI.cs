using UnityEngine;
using UnityEngine.UI;

public class HealthBarUI : MonoBehaviour
{
    [Header("Target")]
    [SerializeField] private Health targetHealth;

    [Header("Optional UI Elements (Assign Either or Both)")]
    [SerializeField] private Slider healthSlider;
    [SerializeField] private Image fillImage;

    private void OnEnable()
    {
        if (targetHealth != null)
        {
            targetHealth.OnHealthChanged += HandleHealthChanged;
            HandleHealthChanged(targetHealth.CurrentHealth, targetHealth.MaxHealth);
        }
    }

    private void OnDisable()
    {
        if (targetHealth != null)
        {
            targetHealth.OnHealthChanged -= HandleHealthChanged;
        }
    }

    private void HandleHealthChanged(int current, int max)
    {
        float normalized = max > 0 ? Mathf.Clamp01((float)current / max) : 0f;

        if (healthSlider != null)
        {
            healthSlider.minValue = 0f;
            healthSlider.maxValue = max > 0 ? max : 1f;
            healthSlider.value = current;
        }

        if (fillImage != null)
        {
            fillImage.fillAmount = normalized;
        }
    }
    public void SetTargetHealth(Health newTarget)
    {
        if (targetHealth != null)
        {
            targetHealth.OnHealthChanged -= HandleHealthChanged;
        }

        targetHealth = newTarget;

        if (targetHealth != null)
        {
            targetHealth.OnHealthChanged += HandleHealthChanged;
            HandleHealthChanged(targetHealth.CurrentHealth, targetHealth.MaxHealth);
        }
    }
}