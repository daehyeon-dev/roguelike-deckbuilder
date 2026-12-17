using System;

public class CardInstance
{
    private readonly CardData cardData;
    public CardData CardData => cardData;
    public string CardName => CardData.CardName;
    
    public int Cost => Math.Max(0, CardData.Cost - CostReduction);
    public int Damage => CardData.Damage + BonusDamage;
    public int HealAmount => CardData.HealAmount;
    public int BlockAmount => CardData.BlockAmount;
    public int DrawAmount => CardData.DrawAmount;
    public string Explain => CardData.Explain;
    public int BonusDamage
    {
        get;
        private set;
    }
    public int CostReduction
    {
        get;
        private set;
    }

    public CardInstance(CardData data)
    {
        if (data == null)
        {
            throw new ArgumentNullException(nameof(data));
        }
        // 원본 데이터 초기화
        cardData = data;
        ResetModifiers();
    }

    public void AddBonusDamage(int amount)
    {
        if (amount <= 0)
            return;
        // 추가 피해량 증가
        BonusDamage += amount;
    }

    public void ReduceCost(int amount)
    {
        if (amount <= 0)
            return;
        if (amount > Cost)
            amount = Cost;
        // 비용 감소량 증가
        CostReduction += amount;
    }

    public void ResetModifiers()
    {
        // 추가 피해량 및 비용 감소량 초기화
        BonusDamage = 0;
        CostReduction = 0;
    }
}
