using UnityEngine;

// УРОВЕНЬ 4.3. Базовый враг. Готов — менять не нужно.
// Наследники меняют поведение, переопределяя (override) методы с пометкой virtual.
[RequireComponent(typeof(Rigidbody))]
public class Enemy : MonoBehaviour
{
    public int health = 3;

    // protected — видно в этом классе и в наследниках, но не снаружи
    protected Rigidbody rb;

    protected virtual void Awake()
    {
        rb = GetComponent<Rigidbody>();
    }

    // Вызывает EnemyHitter, когда шар игрока врезается во врага
    public void Hit(Vector3 fromPosition, float force)
    {
        if (health <= 0) return;
        Vector3 dir = transform.position - fromPosition;
        dir.y = 0f;
        dir = dir.sqrMagnitude < 0.0001f ? Vector3.forward : dir.normalized;

        health--;
        OnHit(dir, force);
        if (health <= 0) Die();
    }

    // Реакция на удар по умолчанию: отлететь назад
    protected virtual void OnHit(Vector3 direction, float force)
    {
        rb.AddForce(direction * force, ForceMode.Impulse);
    }

    // Смерть по умолчанию: исчезнуть через полсекунды
    protected virtual void Die()
    {
        Destroy(gameObject, 0.5f);
    }
}
