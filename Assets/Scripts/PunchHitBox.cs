using System.Collections.Generic;
using UnityEngine;

public class PunchHitbox : MonoBehaviour
{
    [SerializeField] private int damage = 50;
    [SerializeField] private string targetTag = "Enemy";

    private readonly HashSet<Health> hitThisSwing = new HashSet<Health>();

    public void SetDamage(int newDamage)
    {
        if (newDamage < 0)
        {
            Debug.LogWarning($"{name}: Attempted to set negative damage ({newDamage}). Clamping to 0.");
            damage = 0;
            return;
        }

        damage = newDamage;
    }

    public void ResetSwing()
    {
        hitThisSwing.Clear();
    }

    private void OnEnable()
    {
        hitThisSwing.Clear();
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        TryDealDamage(other);
    }

    private void OnTriggerStay2D(Collider2D other)
    {
        TryDealDamage(other);
    }

    private void TryDealDamage(Collider2D other)
    {
        if (!string.IsNullOrEmpty(targetTag) && !other.CompareTag(targetTag))
        {
            return;
        }

        Health targetHealth = other.GetComponentInParent<Health>();
        if (targetHealth == null || targetHealth.IsDead)
        {
            return;
        }

        if (hitThisSwing.Add(targetHealth))
        {
            targetHealth.TakeDamage(damage);
        }
    }
}