using UnityEngine;

// Висит на игроке: при столкновении со врагом наносит удар. Готов — менять не нужно.
public class EnemyHitter : MonoBehaviour
{
    public float hitForce = 6f;

    void OnCollisionEnter(Collision collision)
    {
        Enemy enemy = collision.collider.GetComponentInParent<Enemy>();
        if (enemy == null) return;
        float speedBonus = Mathf.Max(1f, collision.relativeVelocity.magnitude / 3f);
        enemy.Hit(transform.position, hitForce * speedBonus);
    }
}
