using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;

public class CardUIObject : MonoBehaviour, IPointerClickHandler
{
	//SerializeField
	[Header("CardData")]
	[SerializeField] private TMP_Text _cardText;
	private CardInstance _cardInstance;
	private int _cardIndex = -1;
	//private variables

	//private components
	//Event
	public event Action<int> OnCardClicked;
	//public property
	
	//Unity Lifecycle
	
	//region Public Methods
	public void SetCardData(CardInstance cardData, int cardIndex)
	{
		if(gameObject.activeSelf == false)
		{
			gameObject.SetActive(true);
		}
		_cardInstance = cardData;
		_cardIndex = cardIndex;
		DrawCardUI();
	}

	public void Hide()
	{
        _cardText.text = String.Empty;
		_cardInstance = null;
		_cardIndex = -1;
        gameObject.SetActive(false);
	}

    public void OnPointerClick(PointerEventData eventData)
    {
        OnCardClicked?.Invoke(_cardIndex);
    }


    //region Private Methods
    private void DrawCardUI()
	{
		_cardText.text = $"{_cardInstance.CardName}\nCost: {_cardInstance.Cost}\n{_cardInstance.Explain}";
	}

    //region Gizmos

}
