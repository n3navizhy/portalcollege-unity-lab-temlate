using UnityEngine;

// ЗАДАНИЕ 3.4. Дрон висит в воздухе на заданной высоте и плавно покачивается.
// Это «пружина с амортизатором»: чем ниже цели — тем сильнее толкаем вверх,
// а скорость гасим, чтобы дрон не прыгал как мячик.
[RequireComponent(typeof(Rigidbody))]
public class HoverDrone : MonoBehaviour
{
    public float targetHeight = 3f;    // высота зависания
    public float spring = 40f;         // жёсткость «пружины»
    public float damping = 8f;         // сила «амортизатора»
    public float bobAmplitude = 0.5f;  // амплитуда покачивания
    public float bobSpeed = 2f;        // скорость покачивания

    [Header("Бонус 3.4*: следовать за игроком")]
    public Transform follow;           // оставьте пустым, если бонус не делаете
    public Vector3 followOffset = new Vector3(2f, 0f, -2f);

    Rigidbody rb;

    void Awake()
    {
        rb = GetComponent<Rigidbody>();
    }

    void FixedUpdate()
    {
        // 1) Целевая высота с покачиванием:
        //    float target = targetHeight + Mathf.Sin(Time.time * bobSpeed) * bobAmplitude;
        //
        // 2) Ошибка и вертикальная скорость:
        //    float error = target - transform.position.y;
        //    float vy = rb.GetVelocity().y;
        //
        // 3) Ускорение вверх = компенсация гравитации + пружина − амортизатор:
        //    float accel = -Physics.gravity.y + error * spring - vy * damping;
        //    rb.AddForce(Vector3.up * accel, ForceMode.Acceleration);
        //
        // 4) БОНУС: если follow != null — та же формула по X и Z,
        //    чтобы дрон летал рядом с игроком (follow.position + followOffset).

        // ваш код здесь
    }
}
