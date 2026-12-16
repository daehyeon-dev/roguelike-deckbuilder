using TMPro;
using UnityEngine;

public class BattleUIManager : MonoBehaviour
{
	//SerializeField
	[Header("Manager")]
	[SerializeField] private BattleManager _battleManager;
	[Header("UI")]
	[SerializeField] private TMP_Text _turnText;
	[SerializeField] private TMP_Text _playerHP;
	[SerializeField] private TMP_Text _enemyHP;
    [SerializeField] private TMP_Text _energyText;
	[Header("Objects")]
	[SerializeField] private BattleUnitBase _player;
	[SerializeField] private BattleUnitBase _enemy;
	//private variables

	//private components
	
	//public property
	
	//Unity Lifecycle
	private void Awake()
	{
		if (_battleManager == null )
		{
			_battleManager = gameObject.GetComponent<BattleManager>();
		}
	}

    private void OnEnable()
    {
		_battleManager.OnTurnChanged += RefreshTurnText;
        _player.OnHPChanged += RefreshPlayerHPText;
        _enemy.OnHPChanged += RefreshEnemyHPText;
        _battleManager.OnEnergyChanged += RefreshEnergyText;
        _battleManager.OnGameEnd += RefreshTurnText;
        RefreshUI();
    }

    private void Start()
    {
        RefreshUI();
    }

    private void OnDisable()
    {
        _battleManager.OnTurnChanged -= RefreshTurnText;
        _player.OnHPChanged -= RefreshPlayerHPText;
        _enemy.OnHPChanged -= RefreshEnemyHPText;
        _battleManager.OnEnergyChanged -= RefreshEnergyText;
        _battleManager.OnGameEnd -= RefreshTurnText;
    }

    //region Public Methods

    //region Private Methods
    private void RefreshTurnText()
    {
        var currentTurn = _battleManager.CurrentTurn;
        if (currentTurn == BattleManager.BattleTurnState.BattleEnd)
        {
            _turnText.text = currentTurn.ToString();
            return;
        }
        _turnText.text = _battleManager.CurrentTurnOwner.ToString();
    }

    private void RefreshEnemyHPText(int currentHP, int maxHP)
	{
		RefreshHPText(_enemyHP, currentHP, maxHP);
    }
    private void RefreshPlayerHPText(int currentHP, int maxHP)
    {
		RefreshHPText(_playerHP, currentHP, maxHP);
    }

    private void RefreshHPText(TMP_Text targetText, int currentHP, int maxHP)
    {
        targetText.text = $"{currentHP} / {maxHP}";
    }

    private void RefreshEnergyText(int currentEnergy, int maxEnergy)
    {
        _energyText.text = $"Energy\n{currentEnergy} / {maxEnergy}";
    }

    private void RefreshUI()
    {
        RefreshTurnText();
        RefreshPlayerHPText(_player.CurrentHealth, _player.MaxHealth);
        RefreshEnemyHPText(_enemy.CurrentHealth, _enemy.MaxHealth);
        RefreshEnergyText(_battleManager.CurrentEnergy, _battleManager.MaxEnergy);
    }
    //region Gizmos

}
