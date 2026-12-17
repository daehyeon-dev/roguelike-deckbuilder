using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Serialization;

public class CardManager : MonoBehaviour
{
    private const int initHandCount = 3;
    private const int handLimit = 5;
    //SerializeField
    [Header("CardList")]
    [FormerlySerializedAs("_deckCardList")]
    [SerializeField] private List<CardData> _originalDeck = new List<CardData>();
    private readonly List<CardInstance> _handCardList = new List<CardInstance>();
    private readonly List<CardInstance> _discardCardList = new List<CardInstance>();
    private readonly List<CardInstance> _deckCardList = new List<CardInstance>();


    //private variables

    //private components

    //public property

    //Unity Lifecycle
	//region Public Methods
    public CardInstance GetHandCard(int index)
    {
        if (IsValidHandIndex(index) == false)
            return null;
        return _handCardList[index];
    }

    public CardInstance TakeHandCard(int index)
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

    public void DiscardCard(CardInstance card)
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

    public void InitializeBattleDeck()
    {
        _handCardList.Clear();
        _deckCardList.Clear();
        _discardCardList.Clear();
        foreach(var card in _originalDeck)
        {
            if(card != null)
            {
                _deckCardList.Add(new CardInstance(card));
            }
        }
        ShuffleCardList(_deckCardList);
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


    private void ShuffleCardList(List<CardInstance> cardList)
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
