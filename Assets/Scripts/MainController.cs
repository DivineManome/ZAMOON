using TMPro;
using UnityEngine;
using UnityEngine.UI;
using System.Collections;
using Unity.VisualScripting;

public class MainController : MonoBehaviour
{
    [Header("Health")]
    [SerializeField] protected float maxHealth = 100.0f;
    [SerializeField] protected float currentHealth = 100.0f;
    [SerializeField] protected Slider healthSlider;

    [SerializeField] protected float defense = 0.0f;
    public float Defense { get { return defense; } }
    [SerializeField] protected float attack = 0.0f;
    public float Attack { get { return attack; } }
    public float CurrentHealth { get { return currentHealth; } }

    protected Rigidbody2D rb;
    protected bool cooldown = false;
    public bool CoolDown { get { return cooldown; } }

    protected bool isTakingDamage = false;
    public bool IsTakingDamage { get { return isTakingDamage; } }

    private float _healthTimer = 0.5f;

    public virtual void Died()
    {
    }

    public virtual void TakeDamage(float damage)
    {
        if (cooldown == true) { return; }
        float finalDamage = damage - defense;
        if (finalDamage <= 0) { return; }
        if (currentHealth <= finalDamage) { currentHealth = 0; Died(); }
        else { currentHealth -= finalDamage; }

        cooldown = true;
        isTakingDamage = true;
    }

    protected virtual void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        healthSlider.value = maxHealth;
        healthSlider.minValue = 0;
        healthSlider.maxValue = maxHealth;
    }

    protected virtual void Update()
    {
        if (currentHealth < maxHealth && _healthTimer <= 0)
        {
            currentHealth++;
            _healthTimer = 0.5f;
        }
        else if (_healthTimer > 0)
        {
            _healthTimer -= Time.deltaTime;
        }
        healthSlider.value = currentHealth;
    }
}
