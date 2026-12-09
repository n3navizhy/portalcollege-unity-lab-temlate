using System;

// ЗАДАНИЕ 4.1. Оружие — это предмет (наследуется от Item).
// Конструктор уже передаёт общие данные в базовый класс через : base(...).
public class Weapon : Item
{
    public int Damage { get; private set; }

    public Weapon(string name, float weight, int price, int damage)
        : base(name, "оружие", weight, price)
    {
        Damage = damage;
    }

    // Использовать оружие = взять в руки.
    // 1) Запишите это оружие герою: hero.EquippedWeapon = this;
    // 2) Верните сообщение, например: $"{hero.Name} берёт {Name} (+{Damage} к атаке)"
    public override string Use(Hero hero)
    {
        throw new NotImplementedException();
    }
}
