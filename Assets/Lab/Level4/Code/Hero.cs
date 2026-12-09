using System;

// УРОВЕНЬ 4. Герой. Класс готов — менять не нужно, но прочитайте его: он пример реализации интерфейса.
public class Hero : IDamageable
{
    public string Name { get; private set; }
    public int Health { get; private set; }
    public int MaxHealth { get; private set; }
    public int BaseAttack { get; private set; }
    public int Defense { get; set; }              // ставит броня
    public Weapon EquippedWeapon { get; set; }    // ставит оружие

    // Атака = своя сила + урон оружия в руках
    public int Attack => BaseAttack + (EquippedWeapon != null ? EquippedWeapon.Damage : 0);

    public bool IsAlive => Health > 0;

    public Hero(string name, int maxHealth, int baseAttack)
    {
        Name = name;
        MaxHealth = maxHealth;
        Health = maxHealth;
        BaseAttack = baseAttack;
    }

    // Лечение не поднимает здоровье выше максимума
    public void Heal(int amount)
    {
        if (amount <= 0) return;
        Health = Math.Min(MaxHealth, Health + amount);
    }

    // Броня уменьшает урон, но не меньше чем до 1
    public void TakeDamage(int amount)
    {
        int real = Math.Max(1, amount - Defense);
        Health = Math.Max(0, Health - real);
    }
}
