using UnityEngine;

// ЗАДАНИЕ 3.5. Магнит игрока: E — притягивать предметы вокруг, Q — оттолкнуть взрывом.
public class Magnet : MonoBehaviour
{
    public float radius = 8f;          // радиус действия
    public float pullStrength = 30f;   // сила притяжения
    public float pushImpulse = 15f;    // сила отталкивания

    bool pulling;
    bool pushRequested;
    Rigidbody ownRb;

    void Awake()
    {
        ownRb = GetComponent<Rigidbody>();
    }

    void Update()
    {
        pulling = LabInput.Held(LabKey.Pull);
        if (LabInput.Down(LabKey.Push)) pushRequested = true;
    }

    void FixedUpdate()
    {
        if (pulling)
        {
            // 1) Найдите все коллайдеры вокруг:
            //    Collider[] hits = Physics.OverlapSphere(transform.position, radius);
            // 2) Для каждого: Rigidbody rb = hit.attachedRigidbody;
            //    пропустите, если rb == null или rb == ownRb (сам игрок).
            // 3) Направление к магниту и расстояние:
            //    Vector3 dir = transform.position - rb.position; float dist = dir.magnitude;
            // 4) Чем ближе — тем сильнее: float force = pullStrength * (1f - dist / radius);
            //    rb.AddForce(dir.normalized * force, ForceMode.Acceleration);

            // ваш код здесь
        }

        if (pushRequested)
        {
            // 5) Для всех тел в радиусе (кроме себя):
            //    rb.AddExplosionForce(pushImpulse, transform.position, radius, 0.5f, ForceMode.Impulse);

            // ваш код здесь

            pushRequested = false;
        }
    }

    // Рисует радиус магнита в окне Scene
    void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.cyan;
        Gizmos.DrawWireSphere(transform.position, radius);
    }
}
