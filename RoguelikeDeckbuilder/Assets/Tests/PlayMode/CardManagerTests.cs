using NUnit.Framework;
using UnityEngine;

public class CardManagerTests
{
    private GameObject _testObject;
    private CardManager _cardManager;

    [SetUp]
    public void SetUp()
    {
        _testObject = new GameObject("TestCardManager");
        _cardManager = _testObject.AddComponent<CardManager>();
    }

    [TearDown]
    public void TearDown()
    {
        Object.DestroyImmediate(_testObject);
    }

    [Test]
    public void Initialize_HandIsEmpty()
    {
        //Assert
        Assert.IsTrue(_cardManager.IsHandEmpty());
    }

    [TestCase(-1)]
    [TestCase(0)]
    [TestCase(int.MinValue)]
    [TestCase(int.MaxValue)]
    public void GetHandCard_EmptyHand_ReturnsNull(int index)
    {
        //Act
        var cardData = _cardManager.GetHandCard(index);
        //Assert
        Assert.IsNull(cardData);
        Assert.IsTrue(_cardManager.IsHandEmpty());
    }

    [TestCase(-1)]
    [TestCase(0)]
    [TestCase(int.MaxValue)]
    public void TakeHandCard_EmptyHand_ReturnsNull(int index)
    {
        //ACT
        var cardData = _cardManager.TakeHandCard(index);
        //Assert
        Assert.IsNull(cardData);
        Assert.IsTrue(_cardManager.IsHandEmpty());
    }

    [TestCase(-1)]
    [TestCase(0)]
    [TestCase(int.MaxValue)]
    public void DiscardFromHand_EmptyHand_DoesNotThrow(int index)
    {
        //Assert
        Assert.DoesNotThrow(() => _cardManager.DiscardFromHand(index));
        Assert.IsTrue(_cardManager.IsHandEmpty());
    }
    [Test]
    public void DrawCards_EmptyDeck_HandRemainsEmpty()
    {
        //Act
        _cardManager.DrawCards(3);
        //Assert
        Assert.IsTrue(_cardManager.IsHandEmpty());
    }
    [Test]
    public void DiscardCard_NullCard_HandRemainsEmptyAfterDraw()
    {
        //Act
        _cardManager.DiscardCard(null);
        _cardManager.DrawCards(1);
        //Assert
        Assert.IsTrue(_cardManager.IsHandEmpty());
    }
}