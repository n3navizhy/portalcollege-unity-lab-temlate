using System;

// ЗАДАНИЕ 4.1. Броня — тоже предмет. Напишите конструктор и метод Use по образцу Weapon.
public class Armor : Item
{
    public int Defense { get; private set; }

    // Тип брони — "броня". Подсказка: : base(name, "броня", weight, price)
    public Armor(string name, float weight, int price, int defense)
        : base(name, "броня", weight, price)
    {
        Defense = defense;
    }

    // Надеть броню: защита героя становится равна Defense этой брони (не складывается!).
    // Верните сообщение о том, что герой надел броню.
    public override string Use(Hero hero)
    {
        throw new NotImplementedException();
    }
}
