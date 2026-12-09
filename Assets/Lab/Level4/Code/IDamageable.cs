// УРОВЕНЬ 4. Интерфейс «может получать урон». Готов — менять не нужно.
// Интерфейс говорит, ЧТО объект умеет, но не КАК. Реализуют: Hero, Crate, Goblin.
public interface IDamageable
{
    string Name { get; }
    int Health { get; }
    bool IsAlive { get; }
    void TakeDamage(int amount);
}
