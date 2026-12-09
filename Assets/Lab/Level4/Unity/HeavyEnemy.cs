using UnityEngine;

// ЗАДАНИЕ 4.3.2. Тяжеловес: тяжёлый и почти не отлетает.
public class HeavyEnemy : Enemy
{
    public float mass = 5f;
    [Range(0f, 1f)] public float knockbackMultiplier = 0.3f;

    protected override void Awake()
    {
        base.Awake();   // обязательно: базовый Awake находит Rigidbody
        // 1) Сделайте врага тяжёлым: rb.mass = mass;
    }

    protected override void OnHit(Vector3 direction, float force)
    {
        // 2) Вызовите базовую реакцию, но с уменьшенной силой:
        //    base.OnHit(direction, force * knockbackMultiplier);

        base.OnHit(direction, force);   // пока как у обычного — исправьте
    }
}
