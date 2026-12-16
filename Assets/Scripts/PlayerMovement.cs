using DG.Tweening;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Reflection.Metadata.Ecma335;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

public class PlayerMovement_S : MainController
{
    // PAUSE GAME
    public bool _isPaused = false;

    public AudioSource audioSource;
    public AudioClip sfxClip;

    [Header("Movement")]
    [SerializeField] private float moveSpeed = 5f;
    private bool canMove = true;

    [Header("Dash")]
    [SerializeField] private float dashSpeed = 30f;
    [SerializeField] private float dashDuration = 0.5f;
    [SerializeField] private float dashCooldown = 0.5f;
    [SerializeField] private SpriteRenderer spriteRenderer;

    [Header("UI")]
    [SerializeField] private TMP_Text healthDisplay;
    [SerializeField] private Slider staminaSlider;

    [Header("Enemy UI")]
    public Canvas enemyCanvas;
    [SerializeField] private Slider enemyHealthSlider;
    [SerializeField] private TMP_Text enemyName;

    [Header("Buddy")]
    [SerializeField] private BuddyController buddy;

    private Vector2 moveInput;
    private Vector2 lastDirection = Vector2.down;
    private float _mouseAimX = 1f; // 1 = right of player, -1 = left of player (using float instead of a bool because animation blends cant blend a bool)

    private Animator animator;

    private bool isDashing = false;
    public bool IsDashing { get { return isDashing; } }
    private Vector2 dashDirection;
    private float dashEndTime;
    private float attackTimer;
    private float nextDashTime;
    private bool waitFinished = false;
    private bool isStunned = false;

    public bool isAttacking = false;

    public bool IsStunned { get { return isStunned; } }

    [Header("Stamina")]
    public float maxStamina = 50.0f;
    public float currentStamina = 50.0f;
    private float staminaTimer = 0.1f;

    [Header("Attack")]
    private bool canFire = false;
    private bool parried = false;
    public bool Parried { get { return parried; } }
    [SerializeField] private SlashDirection slashWave;

    [Header("Enemy Control")]
    public List<EnemyController> enemies = new List<EnemyController>();

    [SerializeField] Camera playerCamera;
    [SerializeField] UnityEngine.UI.Image takeDamageScreen;

    [SerializeField] private GameObject _notifs;
    [SerializeField] private InventorySystem _inventorySystem;

    private UnityEngine.Color _spriteColor;

    public event Action PlayerDied; // thrown when died, used by UIManager for showing death screen

    protected override void Start()
    {
        animator = GetComponent<Animator>();
        base.Start();
        attack = 30.0f;
        defense = 0.0f;
        staminaSlider.value = maxStamina;
        staminaSlider.minValue = 0;
        staminaSlider.maxValue = maxStamina;

        animator.SetFloat("MouseAimX", _mouseAimX);
    }

    protected override void Update()
    {
        if (enemies.Count <= 0) { enemyCanvas.enabled = false; }
        healthDisplay.text = $"{currentHealth}/{maxHealth}";
        if (currentHealth <= 0) { Died(); healthSlider.value = currentHealth; return; }
        base.Update();
        if (isStunned)
        {
            // Debug.Log("Is stunned");
            StunnedSpriteAnim();
        }
        if (staminaTimer <= 0)
        {
            if (currentStamina < maxStamina)
            {
                currentStamina++;
                staminaTimer = 0.1f;
            }
        }
        else
        {
            staminaTimer -= Time.deltaTime;
        }
        staminaSlider.value = currentStamina;
        enemies.RemoveAll(x => x.Health <= 0);
        if (enemyCanvas.enabled == true && enemies.Count > 0)
        {
            SetEnemyCanvasUp(enemies[0]);
        }
        else
        {
            enemyCanvas.enabled = false;
        }
    }

    void FixedUpdate()
    {
        if (_isPaused) { return; }
        if (isDashing && !isStunned)
        {
            if (Time.time >= dashEndTime)
            {
                isDashing = false;
                animator.SetBool("IsDashing", false);
            }
            else
            {
                rb.linearVelocity = dashDirection * dashSpeed;
                return; // skip normal movement while dashing
            }
        }

        //if (canFire && !isStunned)
        //{
        //}
        if (attackTimer > 0)
        {
            attackTimer -= Time.deltaTime;
        }
        if (!canFire && attackTimer <= 0)
        {
            Debug.Log("attackTimer is true");
            canFire = true;
            animator.SetBool("IsAttacking", false);
            animator.SetBool("IsSlashing", false);
        }

        if (!canMove)
        {
            rb.linearVelocity = Vector2.zero;
            return;
        }

        rb.linearVelocity = moveInput * moveSpeed;
    }

    public void SetEnemyCanvasUp(EnemyController enemy)
    {
        enemyHealthSlider.minValue = 0;
        enemyHealthSlider.maxValue = enemy.MaxHealth;
        enemyHealthSlider.value = enemy.Health;
        enemyName.text = enemy.name;
    }

    public override void TakeDamage(float damage)
    {
        base.TakeDamage(damage);
        StartCoroutine(DamageAnim());
    }

    public IEnumerator DamageAnim()
    {
        UnityEngine.Color orgScreenColor = takeDamageScreen.color;
        Vector3 orgPosCam = playerCamera.transform.position;

        // disables being damaged
        DamagedSpriteAnim();

        // lambda function to turn off color
        System.Action<UnityEngine.Color> turnOffScreen = (pos) =>
        {
            takeDamageScreen.color = orgScreenColor;
        };
        playerCamera.transform.DOShakePosition(0.05f, new Vector3(1.0f, 0f, 0f), 1);
        StartCoroutine(Wait<UnityEngine.Color>(0.2f, turnOffScreen, orgScreenColor));

        // start the wait
        yield return new WaitForSeconds(1);

        // end of function
        cooldown = false;
        isTakingDamage = false;
        playerCamera.transform.position = orgPosCam;
        takeDamageScreen.enabled = false;
    }

    public override void Died()
    {
        rb.linearVelocity = Vector2.zero;
        isDashing = false;
        animator.SetBool("IsDashing", false);

        PlayerDied?.Invoke();
    }

    public void Respawn()
    {
        Debug.Log($"Respawning from {transform.position} to {CheckpointManager.Instance.RespawnPoint}");
        currentHealth = maxHealth;
        transform.position = CheckpointManager.Instance.RespawnPoint;
    }

    public void Stunned(float damage, float duration)
    {
        if (cooldown) { return; }
        float finalDamage = damage - defense;
        if (finalDamage <= 0) { finalDamage = 0; }
        if (currentHealth <= finalDamage) { currentHealth = 0; Died(); }
        else { currentHealth -= finalDamage; }
        canMove = false;
        cooldown = true;
        isStunned = true;
        animator.enabled = false;
        UnityEngine.Color orgColor = new UnityEngine.Color(1f, 1f, 1f, 1f);
        _spriteColor = orgColor;
        System.Action coolDownAction = () =>
        {
            cooldown = false;
        };
        System.Action<UnityEngine.Color> enableMovement = (UnityEngine.Color color) =>
        {
            animator.enabled = true;
            canMove = true;
            isStunned = false;
            spriteRenderer.color = color;
            StartCoroutine(Wait(1, coolDownAction));
        };
        StartCoroutine(Wait<UnityEngine.Color>(1.0f, enableMovement, orgColor));
    }

    public IEnumerator Wait<T>(float duration, System.Action<T> action, T value)
    {
        yield return new WaitForSeconds(duration);
        action(value);
    }

    public IEnumerator Wait(float duration, System.Action action)
    {
        yield return new WaitForSeconds(duration);
        action();
    }

    public void DamagedSpriteAnim()
    {
        UnityEngine.Color color = new UnityEngine.Color(1f, 0f, 0f, 0f);

        color.a = Mathf.PingPong(Time.time * 5f, 0.6f);

        takeDamageScreen.color = color;
    }

    public void StunnedSpriteAnim()
    {
        UnityEngine.Color color = _spriteColor;

        color.a = Mathf.PingPong(Time.time * 10f, 1f);

        //Debug.Log("Changing color to: " + color);

        _spriteColor = color;
        spriteRenderer.color = _spriteColor;
    }

    public void Move(InputAction.CallbackContext context)
    {
        moveInput = context.ReadValue<Vector2>();

        animator.SetBool("isWalking", moveInput != Vector2.zero);

        animator.SetFloat("InputX", moveInput.x);
        animator.SetFloat("InputY", moveInput.y);

        // Only update the last facing direction while moving
        if (moveInput != Vector2.zero)
        {
            lastDirection = moveInput.normalized;

            animator.SetFloat("LatestInputX", lastDirection.x);
            animator.SetFloat("LatestInputY", lastDirection.y);
        }
    }

    public void Dash(InputAction.CallbackContext context)
    {
        // Input actions fire several phases (started, performed, canceled).
        // Only react to "performed" so one key press = one dash.
        if (!context.performed) return;

        // Block the dash if we're already dashing, or the cooldown hasn't finished
        if (isDashing || Time.time < nextDashTime) return;

        if (currentStamina < 20f) { return; }

        // if the player is pressing a direction, use it; otherwise use the last direction they faced.
        // (condition ? valueIfTrue : valueIfFalse is a one-line if/else)
        currentStamina -= 20f;
        dashDirection = moveInput != Vector2.zero ? moveInput.normalized : lastDirection;
        animator.SetBool("IsDashing", true);
        isDashing = true;
        dashEndTime = Time.time + dashDuration;
        nextDashTime = Time.time + dashCooldown;
    }

    public void Fire(InputAction.CallbackContext context)
    {
        if (canFire && !isStunned)
        {
            if (currentStamina < 10f) { return; }
            currentStamina -= 10f;
            Debug.Log(moveInput.x);
            // set can fire to false and wait the attack timer
            canFire = !canFire;
            attackTimer = 1.0f;

            Vector3 mouseWorldPos = Camera.main.ScreenToWorldPoint(Mouse.current.position.ReadValue());
            _mouseAimX = mouseWorldPos.x < transform.position.x ? -1f : 1f; // attack toward mouse postion: left = -1, right = 1
            animator.SetFloat("MouseAimX", _mouseAimX);

            animator.SetBool("IsAttacking", true);
            // play animation here
            System.Action enemyTakeDamage = () =>
            {
                audioSource.PlayOneShot(sfxClip);
                if (enemies.Count > 0)
                {
                    if (!enemyCanvas.enabled) { enemyCanvas.enabled = true; }
                    isAttacking = true;
                }
            };
            StartCoroutine(Wait(0.5f, enemyTakeDamage));
        }
    }

    public void SetAllStats(float _attack, float _defense, float _stamina)
    {
        _isPaused = false;
        attack = _attack;
        defense = _defense;
        maxStamina = _stamina;
    }

    public void ReviveBuddy(InputAction.CallbackContext context)
    {
        if (buddy && !isStunned && buddy.ReviveCanvas.enabled == true)
        {
            buddy.SetGetHealth = 10;
        }
    }

    public void Slash(InputAction.CallbackContext context)
    {
        if (canFire && !isStunned)
        {
            if (currentStamina < 25f) { return; }
            currentStamina -= 25f;
            // set can fire to false and wait the attack timer
            canFire = !canFire;
            attackTimer = .5f;
            // play animation here
            animator.SetFloat("InputX", lastDirection.x);
            animator.SetBool("IsSlashing", true);
            System.Action FireSlash = () =>
            {
                SlashDirection cloneSlash = Instantiate(slashWave, transform.position, Quaternion.identity);
                cloneSlash.Initialize(lastDirection * 10f, this);
            };
            StartCoroutine(Wait(0.3f, FireSlash));
            // destory object in this script or in the collider script?
            //StartCoroutine(Wait(1, destroyObject));
        }
    }

    public void Parry(InputAction.CallbackContext context)
    {
        if (canFire && !isStunned)
        {
            // set can fire to false and wait the attack timer
            canFire = !canFire;
            attackTimer = .7f;
            //ParryAttack(0.2f);
            // same animation as basic attack
            // code to see bullets are inside the player.
        }
    }

    public void CallBuddy(InputAction.CallbackContext context)
    {
        buddy.TraveledLocation = new Vector3(0f, 0f, 0f);
        buddy.buddyState = BuddyController.BuddyState.OnPlayer;
    }

    public void SendBuddy(InputAction.CallbackContext context)
    {
        Vector2 mouseScreenPos = Mouse.current.position.ReadValue();
        Vector3 pos = Camera.main.ScreenToWorldPoint(mouseScreenPos);
        pos.z = 0.0f;
        buddy.TraveledLocation = pos;
        buddy.buddyState = BuddyController.BuddyState.Traveled;
    }

    public IEnumerator ParryAttack(float duration)
    {
        parried = true;
        yield return new WaitForSeconds(duration);
        parried = false;
    }

    public void OpenInventory(InputAction.CallbackContext context)
    {
        if (_inventorySystem.GetCanvas.enabled)
            _inventorySystem.CloseTab();
        else
            _inventorySystem.OpenTab();
    }

    public void AddToInventory(Item item)
    {
        _inventorySystem.AddItem(item);

        _notifs.SetActive(true);

        System.Action setActiveFalse = () =>
        {
            _notifs.SetActive(false);
        };

        StartCoroutine(Wait(3, setActiveFalse));
    }
}