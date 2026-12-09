using UnityEngine;

// ЗАДАНИЕ 4.3.3. Летун: парит в воздухе, от удара закручивается, а умирая — падает.
public class FloatEnemy : Enemy
{
    public float hoverHeight = 2f;
    public float spring = 20f;
    public float damping = 5f;
    public float spinTorque = 5f;

    protected override void Awake()
    {
        base.Awake();
        // 1) Отключите обычную гравитацию: rb.useGravity = false;
    }

    void FixedUpdate()
    {
        if (health <= 0) return;
        // 2) Парение — как дрон из уровня 3 (без компенсации гравитации — её нет):
        //    float error = hoverHeight - transform.position.y;
        //    float vy = rb.GetVelocity().y;
        //    rb.AddForce(Vector3.up * (error * spring - vy * damping), ForceMode.Acceleration);
    }

    protected override void OnHit(Vector3 direction, float force)
    {
        base.OnHit(direction, force);
        // 3) Закрутить: rb.AddTorque(Random.onUnitSphere * spinTorque, ForceMode.Impulse);
    }

    protected override void Die()
    {
        // 4) Перед смертью включить гравитацию, чтобы летун рухнул: rb.useGravity = true;
        base.Die();
    }
}
