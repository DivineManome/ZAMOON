using System.Reflection.Metadata.Ecma335;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using System;

public class EnemyController : MonoBehaviour
{
    public Transform player;
    [Header("Basic Stats")]
    [SerializeField] protected float _health;
    [SerializeField] protected float _maxHealth;
    public bool _isImmuneToDamage = false;
    protected float _defense = 0.0f;
    //[SerializeField] protected string _name;
    public float Health { get { return _health; } }
    public float MaxHealth { get { return _maxHealth; } }

    [SerializeField] private CircleCollider2D attackRadius;
    public CircleCollider2D AttackRadius { get { return attackRadius; } }
    [SerializeField] protected Item _itemDrop;

    protected bool died = false;
    protected bool hasGotDrop = false;

    public bool GetDied { get { return died; } }

    [Header("Player")]
    protected GameObject _targetAttacking = null;
    protected MainController _mController;

    public GameObject SetTargetAttacking { set { _targetAttacking = value; } }


    public event Action EnemyDied;
    private bool _deathEventSent = false;

    public void TakeDamage(float damage)
    {
        if (_isImmuneToDamage == false)
        { 
            if (damage - _defense <= 0) { return; }
            _health -= damage - _defense; 
        }
    }

    protected virtual void Update()
    {
        if (_targetAttacking != null)
        {
            _mController = _targetAttacking.GetComponent<MainController>();
        }
        if (_health <= 0)
        {
            if (!_deathEventSent)
            {
                _deathEventSent = true;
                EnemyDied?.Invoke();
            }
            Died();
        }
    }

    protected virtual void Died() 
    { 
    
    }
}
