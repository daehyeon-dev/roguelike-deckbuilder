using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

public class InputManager : MonoBehaviour
{
	//SerializeField
	//private variables
    private readonly List<InputAction> _cardInputs = new List<InputAction>();
    //private components
    private PlayerInput _playerInput;
    //Events
    public event Action<int> OnCardSlotPressed;
    //public property
    public static InputManager Instance { get; private set; }
	//Unity Lifecycle
	private void Awake()
	{
        if(Instance == null)
        {
            Instance = this;
        }
        else
        {
            Destroy(gameObject);
            return;
        }
        if(_playerInput == null)
        {
            _playerInput = GetComponent<PlayerInput>();
        }
        _cardInputs.Add(_playerInput.actions["FirstCardUse"]);
        _cardInputs.Add(_playerInput.actions["SecondCardUse"]);
        _cardInputs.Add(_playerInput.actions["ThirdCardUse"]);
        _cardInputs.Add(_playerInput.actions["FourthCardUse"]);
        _cardInputs.Add(_playerInput.actions["FifthCardUse"]);
    }

    private void OnEnable()
    {
        if (Instance != this)
        {
            return;
        }
        foreach (var action in _cardInputs)
        {
            action.performed += HandleCard;
        }
    }

	private void OnDisable()
    {
        if (Instance != this)
        {
            return;
        }
        foreach (var action in _cardInputs)
        {
            action.performed -= HandleCard;
        }
    }

    //region Public Methods

    //region Private Methods
    private void HandleCard(InputAction.CallbackContext context)
    {
        int index = _cardInputs.IndexOf(context.action);

        if (index < 0)
            return;

        OnCardSlotPressed?.Invoke(index);
    }
    //region Gizmos

}
