using System;

// ЗАДАНИЕ 4.2. Ящик можно разбить — значит, он реализует интерфейс IDamageable.
// Все члены интерфейса уже объявлены — напишите их тела.
public class Crate : IDamageable
{
    public string Name => "Ящик";
    public int Health { get; private set; }

    public Crate(int durability)
    {
        Health = durability;
    }

    // Жив, пока прочность больше 0
    public bool IsAlive => throw new NotImplementedException();

    // Уменьшить Health на amount, но не ниже 0. Отрицательный урон игнорировать.
    public void TakeDamage(int amount)
    {
        throw new NotImplementedException();
    }
}
