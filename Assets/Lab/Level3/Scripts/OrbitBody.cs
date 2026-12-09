using UnityEngine;

// ЗАДАНИЕ 3.3. Спутник летает по орбите вокруг планеты — только за счёт силы притяжения.
[RequireComponent(typeof(Rigidbody))]
public class OrbitBody : MonoBehaviour
{
    public Transform center;            // планета
    public float gravityStrength = 50f; // «масса» планеты (G·M)

    Rigidbody rb;

    void Start()
    {
        rb = GetComponent<Rigidbody>();
        rb.useGravity = false;          // обычная гравитация вниз нам мешает

        // 1) Дайте спутнику начальную скорость ПО КАСАТЕЛЬНОЙ к орбите.
        //    Vector3 toCenter = center.position - transform.position;
        //    float r = toCenter.magnitude;
        //    Vector3 tangent = Vector3.Cross(toCenter, Vector3.up).normalized;
        //    Скорость для круговой орбиты: v = корень(G / r) → Mathf.Sqrt(gravityStrength / r)
        //    rb.SetVelocity(tangent * скорость);

        // ваш код здесь
    }

    void FixedUpdate()
    {
        if (center == null) return;

        // 2) Каждый шаг физики тяните спутник к центру.
        //    Сила слабеет с расстоянием: a = G / r²
        //    Vector3 toCenter = center.position - transform.position;
        //    float r = toCenter.magnitude;
        //    rb.AddForce(toCenter.normalized * (gravityStrength / (r * r)), ForceMode.Acceleration);

        // ваш код здесь
    }
}
