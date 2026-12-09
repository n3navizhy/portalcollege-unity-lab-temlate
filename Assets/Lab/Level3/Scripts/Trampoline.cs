using UnityEngine;

// ЗАДАНИЕ 3.1. Батут: всё, что на него падает, подбрасывает вверх.
public class Trampoline : MonoBehaviour
{
    [Tooltip("Сила отскока")]
    public float bounceImpulse = 12f;

    void OnCollisionEnter(Collision collision)
    {
        // 1) Получите Rigidbody того, кто упал на батут: collision.rigidbody
        //    Если он null (например, это пол) — выйдите из метода (return).
        //
        // 2) Обнулите вертикальную скорость, иначе высота отскока будет зависеть от высоты падения:
        //    Vector3 v = rb.GetVelocity(); v.y = 0f; rb.SetVelocity(v);
        //
        // 3) Подбросьте вверх ИМПУЛЬСОМ:
        //    rb.AddForce(Vector3.up * bounceImpulse, ForceMode.Impulse);

        // ваш код здесь
    }
}
