using System.Collections.Generic;
using UnityEngine;

public class CardManager : MonoBehaviour
{
    private const int initHandCount = 3;
    private const int handLimit = 5;
    //SerializeField
    [Header("CardList")]
    [SerializeField] private List<CardData> _handCardList = new List<CardData>();
    [SerializeField] private List<CardData> _discardCardList = new List<CardData>();
    [SerializeField] private List<CardData> _deckCardList = new List<CardData>();


    //private variables

    //private components

    //public property

    //Unity Lifecycle
	//region Public Methods
    public CardData GetHandCard(int index)
    {
        if (IsValidHandIndex(index) == false)
            return null;
        return _handCardList[index];
    }

    public CardData TakeHandCard(int index)
    {
        var card = GetHandCard(index);

        if (card == null)
            return null;
           
        _handCardList.RemoveAt(index);
        return card;
    }

    public void DiscardFromHand(int index)
    {
        var card = TakeHandCard(index);

        if (card == null)
            return;
        DiscardCard(card);
    }

    public void DiscardCard(CardData card)
    {
        if(card == null) return;
        _discardCardList.Add(card);
    }

    public void DrawCards(int count)
    {
        for(int i = 0;  i < count; i++)
        {
            DrawCard();
        }
    }

    public void DrawHandCard()
    {
        int count = initHandCount - _handCardList.Count;
        if(count > 0)
            DrawCards(count);
    }

    public bool IsHandEmpty()
    {
        return _handCardList.Count == 0;
    }
    //region Private Methods
    private void DrawCard()
    {
        if (_handCardList.Count >= handLimit)
        {
            return;
        }
        if (_deckCardList.Count == 0)
        {
            if (_discardCardList.Count == 0)
                return;
            fillCardToDeck();
            ShuffleCardList(_deckCardList);
        }
        var card = _deckCardList[0];
        _handCardList.Add(card);
        _deckCardList.RemoveAt(0);
    }


    private void ShuffleCardList(List<CardData> cardList)
    {
        for(int i = cardList.Count - 1; i > 0; i--)
        {
            int randomIndex = Random.Range(0, i + 1);

            var temp = cardList[i];
            cardList[i] = cardList[randomIndex];
            cardList[randomIndex] = temp;
        }
    }

    private void fillCardToDeck()
    {
        _deckCardList.AddRange(_discardCardList);
        _discardCardList.Clear();
    }

    private bool IsValidHandIndex(int index)
    {
        return index >= 0 && index < _handCardList.Count;
    }
	//region Gizmos

}
