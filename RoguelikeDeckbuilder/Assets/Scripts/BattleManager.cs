using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BattleManager : MonoBehaviour
{
	//enum
	public enum TurnOwner
	{
		Player,
		Enemy
	}
	public enum BattleTurnState
	{
		Actable,
		Busy,
		BattleEnd
	}

	//SerializeField
	[Header("BattleUnitBase")]
	[SerializeField] private BattleUnitBase _playerUnit;
    [SerializeField] private UnitAttack _playerUnitAttack;
    [SerializeField] private BattleUnitBase _enemyUnit;
	[SerializeField] private UnitAttack _enemyUnitAttack;
	[SerializeField] private InputManager _inputManager;
	[Header("UI")]
	//[SerializeField] private List<CardData> hand = new List<CardData>();
	[SerializeField] private List<CardUIObject> handUI = new List<CardUIObject>();
	[Header("Manager")]
	[SerializeField] private CardManager _cardManager;
	//private variables
	private BattleTurnState _currentTurn;
	private TurnOwner _currentTurnOwner;
    private int _maxEnergy = 3;
	private int _currentEnergy;
	//private components

	//Events
	public event Action OnTurnChanged;
	public event Action<int, int> OnEnergyChanged;
	public event Action OnGameEnd;
	//public property
	public TurnOwner CurrentTurnOwner
	{	get { return _currentTurnOwner; }
		private set
		{
			if(_currentTurnOwner != value)
			{
				_currentTurnOwner = value;
				OnTurnChanged?.Invoke();
			}
		}
	}

	public BattleTurnState CurrentTurn
	{
		get { return _currentTurn; }
		private set
		{ if(_currentTurn != value)
			{
				_currentTurn = value;
                if (value == BattleTurnState.BattleEnd)
					OnGameEnd?.Invoke();
            }
		}
	}

	public int CurrentEnergy
	{
		get { return _currentEnergy; }
		private set
		{
			int newEnergy = Mathf.Clamp(value, 0, _maxEnergy);


			if (_currentEnergy == newEnergy)
				return;
			_currentEnergy = newEnergy;
			OnEnergyChanged?.Invoke(CurrentEnergy, _maxEnergy);
		}
	}

	public int MaxEnergy
	{
		get { return _maxEnergy; }
	}
	//Unity Lifecycle

    private void OnEnable()
    {
		if (_inputManager != null)
		{
            _inputManager.OnCardSlotPressed += UseCard;
		}
		else
		{
			Debug.LogError("InputManager is Null");
		}
		foreach (var handCard in handUI)
		{
			handCard.OnCardClicked += UseCard;
		}
    }

    private void Start()
    {
		_cardManager.InitializeBattleDeck();
		StartPlayerTurn();
    }

	private void OnDisable()
	{
		if (_inputManager != null)
		{
            _inputManager.OnCardSlotPressed -= UseCard;
		}
		else
		{
            Debug.LogError("InputManager is Null");
        }
		foreach (var handCard in handUI)
		{
			handCard.OnCardClicked -= UseCard;
		}
    }

    //region Public Methods
    public void CallPlayerTurnEnd()
	{
		PlayerTurnEnd();
	}

	//region Private Methods
	private void PlayerAttack(int damage)
	{
		if (!_playerUnit.IsDead && !_enemyUnit.IsDead)
		{
			_playerUnitAttack.Attack(_enemyUnit, damage);
		}
	}
	
	private void PlayerHeal(int healAmount)
	{
		if(!_playerUnit.IsDead)
		{
			_playerUnit.Heal(healAmount);
		}
	}

	private void EnemyAttackRoutine()
	{
		if (CurrentTurnOwner != TurnOwner.Enemy)
			return;
        if (!_playerUnit.IsDead && !_enemyUnit.IsDead)
		{
			CurrentTurn = BattleTurnState.Busy;
			StartCoroutine(EnemyTurnRoutine());
        }
	}

	private void StartPlayerTurn()
	{
        CurrentTurnOwner = TurnOwner.Player;
		CurrentTurn = BattleTurnState.Actable;
		SetCurrentEnergy();
		DrawHandCard();
    }

	private void StartEnemyTurn()
	{
        CurrentTurnOwner = TurnOwner.Enemy;
        EnemyAttackRoutine();
	}

	private void BattleEnd()
	{
		CurrentTurn = BattleTurnState.BattleEnd;
	}

	private IEnumerator EnemyTurnRoutine()
	{
		yield return new WaitForSeconds(3);
        _enemyUnitAttack.Attack(_playerUnit);
        if (_playerUnit.IsDead)
        {
            BattleEnd();
        }
        else
        {
            StartPlayerTurn();
        }
    }

	private void UseCard(int index)
	{
        if (CurrentTurn != BattleTurnState.Actable)
            return;
		if (CurrentTurnOwner != TurnOwner.Player)
			return;
        var card = _cardManager.GetHandCard(index);

		if(card == null)
		{
			return;
		}

        if (card.Cost > CurrentEnergy)
        {
            Debug.Log("에너지가 부족합니다.");
            return;
        }

        CurrentTurn = BattleTurnState.Busy;

		card = _cardManager.TakeHandCard(index);

        if (card.Damage > 0)
		{
			PlayerAttack(card.Damage);
		}

		if(card.HealAmount > 0)
		{
			PlayerHeal(card.HealAmount);
        }

		if(card.DrawAmount > 0)
		{
			DrawCard(card.DrawAmount);
		}

		CurrentEnergy -= card.Cost;

		Discard(card);

        if (_enemyUnit.IsDead)
        {
            BattleEnd();
			return;
        }


		CurrentTurn = BattleTurnState.Actable;

		if(_cardManager.IsHandEmpty())
		{
			PlayerTurnEnd();
			return;
		}
    }

	private void RefreshHandUI()
	{
        for (int i = 0; i < handUI.Count; i++)
        {
			var hand = _cardManager.GetHandCard(i);
			if (hand != null)
			{
                handUI[i].SetCardData(hand, i);
			}
			else
			{
                //Debug.Log($"{i} hand is Null.");
				handUI[i].Hide();
            }
        }
    }

	private void PlayerTurnEnd()
	{
        if (CurrentTurn != BattleTurnState.Actable)
        {
			return;
        }
		if (CurrentTurnOwner != TurnOwner.Player)
			return;
        if (!_enemyUnit.IsDead)
		{
			DiscardAllHand();
            StartEnemyTurn();
        }
	}

	//private void Discard(int index)
	//{
	//	_cardManager.DiscardFromHand(index);
	//	RefreshHandUI();
	//}

	private void Discard(CardInstance cardData)
	{
		_cardManager.DiscardCard(cardData);
		RefreshHandUI();
	}

	private void DiscardAllHand()
	{
		while(_cardManager.IsHandEmpty() == false)
		{
            _cardManager.DiscardFromHand(0);
        }
		RefreshHandUI() ;
	}

	private void DrawCard(int count)
	{
		_cardManager.DrawCards(count);
		RefreshHandUI() ;
	}

	private void DrawHandCard()
	{
		_cardManager.DrawHandCard();
		RefreshHandUI() ;
	}

	private void SetCurrentEnergy()
	{
        CurrentEnergy = _maxEnergy;
    }
    //region Gizmos

}
