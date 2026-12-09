using System;

// ЗАДАНИЕ 4.2. Гоблин в доспехах — тоже IDamageable, но урон уменьшается бронёй.
public class Goblin : IDamageable
{
    public string Name { get; private set; }
    public int Health { get; private set; }
    public int Armor { get; private set; }

    public Goblin(string name, int health, int armor)
    {
        Name = name;
        Health = health;
        Armor = armor;
    }

    public bool IsAlive => throw new NotImplementedException();

    // Реальный урон = amount − Armor, но не меньше 1. Health не ниже 0.
    public void TakeDamage(int amount)
    {
        throw new NotImplementedException();
    }
}
