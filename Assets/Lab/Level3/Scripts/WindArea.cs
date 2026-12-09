using UnityEngine;

// ЗАДАНИЕ 3.2. Зона ветра: пока объект внутри — его сдувает, ветер дует порывами.
// На объекте стоит BoxCollider с галочкой Is Trigger.
public class WindArea : MonoBehaviour
{
    public Vector3 direction = Vector3.right;  // куда дует ветер
    public float strength = 20f;               // сила ветра
    [Range(0f, 1f)] public float gustAmount = 0.6f;  // насколько сильно «гуляют» порывы
    public float gustSpeed = 1.5f;             // как быстро меняются порывы

    void OnTriggerStay(Collider other)
    {
        // 1) Rigidbody объекта в зоне: other.attachedRigidbody. Если null — return.
        //
        // 2) Множитель порыва от 1 - gustAmount до 1 + gustAmount.
        //    Mathf.PerlinNoise даёт плавный «шум» от 0 до 1:
        //    float noise = Mathf.PerlinNoise(Time.time * gustSpeed, 0f);
        //    float gust = 1f + gustAmount * (noise * 2f - 1f);
        //
        // 3) Сила ветра не должна зависеть от массы — используйте ForceMode.Acceleration:
        //    rb.AddForce(direction.normalized * strength * gust, ForceMode.Acceleration);

        // ваш код здесь
    }
}
