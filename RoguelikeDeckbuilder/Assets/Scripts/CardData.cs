using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Serialization;

[CreateAssetMenu(menuName = "Card/Card Data")]
public class CardData : ScriptableObject
{
	[FormerlySerializedAs("cardName")]
	[SerializeField] private string _cardName;
	[FormerlySerializedAs("cost")]
	[SerializeField] private int _cost;
	[FormerlySerializedAs("damage")]
	[SerializeField] private int _damage;
	[FormerlySerializedAs("healAmount")]
	[SerializeField] private int _healAmount;
	[FormerlySerializedAs("blockAmount")]
	[SerializeField] private int _blockAmount;
	[FormerlySerializedAs("drawAmount")]
	[SerializeField] private int _drawAmount;
	[FormerlySerializedAs("explain")]
	[SerializeField] private string _explain;

	public string CardName => _cardName;
	public int Cost => _cost;
	public int Damage => _damage;
	public int HealAmount => _healAmount;
	public int BlockAmount => _blockAmount;
	public int DrawAmount => _drawAmount;
	public string Explain => _explain;
}
