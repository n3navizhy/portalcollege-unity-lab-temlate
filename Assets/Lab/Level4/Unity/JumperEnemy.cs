using UnityEngine;

// ЗАДАНИЕ 4.3.1. Прыгун: от удара отлетает И подпрыгивает.
public class JumperEnemy : Enemy
{
    public float jumpImpulse = 6f;

    protected override void OnHit(Vector3 direction, float force)
    {
        // 1) Сначала обычная реакция базового класса: base.OnHit(direction, force);
        // 2) Потом подпрыгнуть: rb.AddForce(Vector3.up * jumpImpulse, ForceMode.Impulse);

        base.OnHit(direction, force);   // пока только это — допишите прыжок
    }
}
