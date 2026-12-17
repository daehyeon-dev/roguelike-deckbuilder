using NUnit.Framework;
using UnityEngine;

public class BattleUnitBaseTests
{
    private GameObject _testObject;
    private BattleUnitBase _unit;

    [SetUp]
    public void SetUp()
    {
        _testObject = new GameObject("TestUnit");
        _unit = _testObject.AddComponent<BattleUnitBase>();
    }

    [TearDown]
    public void TearDown()
    {
        Object.DestroyImmediate(_testObject);
    }

    [Test]
    public void Initialize_HealthEqualsMaxHealth()
    {
        Assert.AreEqual(_unit.MaxHealth, _unit.CurrentHealth);
        Assert.IsFalse(_unit.IsDead);
    }

    [Test]
    public void TakeDamage_ValidDamage_DecreasesHealth()
    {
        //Arrange
        int damage = 30;

        //Act
        _unit.TakeDamage(damage);

        //Assert
        Assert.AreEqual(_unit.MaxHealth - damage, _unit.CurrentHealth);
        Assert.IsFalse(_unit.IsDead);
    }

    [Test]
    public void Heal_ValidAmount_IncreasesHealth()
    {
        //Arrange
        int damage = 40;
        int heal = 20;

        //Act
        _unit.TakeDamage(damage);
        _unit.Heal(heal);

        //Assert
        Assert.AreEqual(_unit.MaxHealth - damage + heal, _unit.CurrentHealth);
        Assert.IsFalse(_unit.IsDead);
    }

    [Test]
    public void TakeDamage_LethalDamage_UnitDies()
    {
        //Arrange
        int damage = _unit.CurrentHealth;

        //Act
        _unit.TakeDamage(damage);

        //Assert
        Assert.AreEqual(0, _unit.CurrentHealth);
        Assert.IsTrue(_unit.IsDead);
        Assert.IsFalse(_testObject.activeSelf);
    }

    [Test]
    public void TakeDamage_ExcessiveDamage_HealthClampedToZero()
    {
        //Arrange
        int damage = _unit.MaxHealth + 50;

        //Act
        _unit.TakeDamage(damage);

        //Assert
        Assert.AreEqual(0, _unit.CurrentHealth);
        Assert.IsTrue(_unit.IsDead);
        Assert.IsFalse(_testObject.activeSelf);
    }

    [TestCase(-30)]
    [TestCase(0)]
    [TestCase(int.MinValue)]
    public void TakeDamage_InvalidDamage_HealthUnchanged(int damage)
    {
        //Arrange
        int health = _unit.CurrentHealth;

        //Act
        _unit.TakeDamage(damage);

        //Assert
        Assert.AreEqual(health, _unit.CurrentHealth);
        Assert.IsFalse(_unit.IsDead);
        Assert.IsTrue(_testObject.activeSelf);
    }

    [Test]
    public void Heal_ExcessiveAmount_HealthClampedToMax()
    {
        //Arrange
        int damage = 30;
        int heal = _unit.MaxHealth;

        //Act
        _unit.TakeDamage(damage);
        _unit.Heal(heal);

        //Assert
        Assert.AreEqual(_unit.MaxHealth, _unit.CurrentHealth);
        Assert.IsFalse(_unit.IsDead);
    }

    [TestCase(-30)]
    [TestCase(0)]
    [TestCase(int.MinValue)]
    public void Heal_InvalidAmount_HealthUnchanged(int healAmount)
    {
        //Arrange
        _unit.TakeDamage(40);
        int health = _unit.CurrentHealth;

        //Act
        _unit.Heal(healAmount);

        //Assert
        Assert.AreEqual(health, _unit.CurrentHealth);
        Assert.IsFalse(_unit.IsDead);
    }

    [Test]
    public void TakeDamage_AfterDeath_HealthUnchanged()
    {
        //Arrange
        int damage = 30;

        //Act
        _unit.TakeDamage(_unit.CurrentHealth);
        _unit.TakeDamage(damage);

        //Assert
        Assert.AreEqual(0, _unit.CurrentHealth);
        Assert.IsTrue(_unit.IsDead);
        Assert.IsFalse(_testObject.activeSelf);
    }

    [Test]
    public void Heal_AfterDeath_HealthUnchanged()
    {
        //Arrange
        int heal = 30;

        //Act
        _unit.TakeDamage(_unit.CurrentHealth);
        _unit.Heal(heal);

        //Assert
        Assert.AreEqual(0, _unit.CurrentHealth);
        Assert.IsTrue(_unit.IsDead);
        Assert.IsFalse(_testObject.activeSelf);
    }

    [Test]
    public void Heal_IntMaxValue_HealthClampedToMax()
    {
        //Arrange
        int damage = 30;
        int heal = int.MaxValue;

        //Act
        _unit.TakeDamage(damage);
        _unit.Heal(heal);

        //Assert
        Assert.AreEqual(_unit.MaxHealth, _unit.CurrentHealth);
        Assert.IsFalse(_unit.IsDead);
        Assert.IsTrue(_testObject.activeSelf);
    }

    [Test]
    public void TakeDamage_ValidDamage_InvokesHPChanged()
    {
        //Arrange
        int damage = 30;
        int hPChangedCount = 0;
        int receivedCurrentHealth = -1;
        int receivedMaxHealth = -1;
        _unit.OnHPChanged += (current, max) =>
        {
            hPChangedCount++;
            receivedCurrentHealth = current;
            receivedMaxHealth = max;
        };

        //Act
        _unit.TakeDamage(damage);

        //Assert
        Assert.AreEqual(1, hPChangedCount);
        Assert.AreEqual(_unit.MaxHealth - 30, receivedCurrentHealth);
        Assert.AreEqual(_unit.MaxHealth, receivedMaxHealth);
    }

    [Test]
    public void Heal_ValidAmount_InvokesHPChanged()
    {
        //Arrange
        _unit.TakeDamage(40);
        int heal = 20;
        int hPChangedCount = 0;
        int receivedCurrentHealth = -1;
        int receivedMaxHealth = -1;
        _unit.OnHPChanged += (current, max) =>
        {
            hPChangedCount++;
            receivedCurrentHealth = current;
            receivedMaxHealth = max;
        };
        //Act
        _unit.Heal(heal);
        //Assert
        Assert.AreEqual(1, hPChangedCount);
        Assert.AreEqual(_unit.MaxHealth - 20, receivedCurrentHealth);
        Assert.AreEqual(_unit.MaxHealth, receivedMaxHealth);
    }

    [Test]
    public void HealthUnchanged_DoesNotInvokeHPChanged()
    {
        //Arrange
        int hPChangedCount = 0;
        _unit.OnHPChanged += (int temNum1, int temNum2) => hPChangedCount++;
        //Act
        _unit.TakeDamage(0);
        _unit.TakeDamage(-30);
        _unit.Heal(0);
        _unit.Heal(30);
        //Assert
        Assert.AreEqual(0, hPChangedCount);
    }

    [Test]
    public void TakeDamage_LethalDamage_InvokesDeathOnce()
    {
        //Arrange
        int deathCount = 0;
        _unit.OnDeath += () => deathCount++;
        //Act & Assert
        _unit.TakeDamage(_unit.CurrentHealth);
        Assert.AreEqual(1, deathCount);
        _unit.TakeDamage(30);
        Assert.AreEqual(1, deathCount);
        _unit.Heal(30);
        Assert.AreEqual(1, deathCount);
    }

    [Test]
    public void TakeDamage_NonLethalDamage_DoesNotInvokeDeath()
    {
        //Arrange
        int deathCount = 0;
        _unit.OnDeath += () => deathCount++;
        //Act
        _unit.TakeDamage(30);
        //Assert
        Assert.AreEqual(0, deathCount);
    }
}