using System;

// ЗАДАНИЕ 4.1. Зелье лечения.
public class Potion : Item
{
    public int HealAmount { get; private set; }

    public Potion(string name, float weight, int price, int healAmount)
        : base(name, "зелье", weight, price)
    {
        HealAmount = healAmount;
    }

    // Выпить зелье: вылечить героя на HealAmount (у Hero есть метод Heal) и вернуть сообщение.
    public override string Use(Hero hero)
    {
        throw new NotImplementedException();
    }
}
