using System;
using UnityEngine;

public class BattleUnitBase : MonoBehaviour
{
	//SerializeField
	[Header("Stats")]
	[Min(1)]
	[SerializeField] private int _maxHealth = 100;
	//private variables
	private int _currentHealth;
	//private components

	//Events
	public event Action<int,int> OnHPChanged;
	public event Action OnDeath;
	//public property
	public int CurrentHealth
	{
		get
		{
			return _currentHealth;
		}
		private set
		{
			int newHealth = Mathf.Clamp(value, 0, MaxHealth);
			if (newHealth == CurrentHealth)
				return;
			_currentHealth = newHealth;
			OnHPChanged?.Invoke(_currentHealth, _maxHealth);
		}
	}
	public int MaxHealth => _maxHealth;
	public bool IsDead => CurrentHealth <= 0;
	//Unity Lifecycle
	protected virtual void Awake()
	{
		_maxHealth = Mathf.Max(1, MaxHealth);
		_currentHealth = _maxHealth;
	}

	//region Public Methods
	public void TakeDamage(int damage)
	{
        if (IsDead)
            return;
        if (damage <= 0)
            return;
        HPChange(-1 * damage);
	}
	public void Heal(int healAmount)
	{
        if (IsDead)
            return;
        if (healAmount <= 0)
            return;
        HPChange(healAmount);
	}
	//region Private Methods
	private void Dead()
	{
        Debug.Log($"{gameObject.name} is Dead");
		OnDeath?.Invoke();
		gameObject.SetActive(false);
	}

	private void HPChange(int amount)
	{
		int availableHeal = MaxHealth - CurrentHealth;
		int availabeDamage = -1 * CurrentHealth;
		int actualAmount = Math.Clamp(amount, availabeDamage, availableHeal);
		CurrentHealth += actualAmount;
		if(actualAmount < 0)
            Debug.Log($"{gameObject.name} Get {-1 * actualAmount} damage. Current HP is {CurrentHealth}");
		else if(actualAmount > 0)
            Debug.Log($"{gameObject.name} Get {actualAmount} recovery. Current HP is {CurrentHealth}");
        if (CurrentHealth <= 0)
			Dead();
    }
	//region Gizmos

}
