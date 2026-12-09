using UnityEngine;

// Игрок-шар. Движение и прыжок УЖЕ работают — это пример, как пользоваться AddForce.
// Задание 3.6 (бонус) — дописать рывок в методе DoDash.
[RequireComponent(typeof(Rigidbody))]
public class BallController : MonoBehaviour
{
    public float moveForce = 15f;     // сила разгона (ForceMode.Force)
    public float jumpImpulse = 6f;    // сила прыжка (ForceMode.Impulse)
    public float dashSpeed = 12f;     // скорость рывка (для задания 3.6)
    public float dashCooldown = 1f;   // перезарядка рывка в секундах

    Rigidbody rb;
    Transform cam;
    Vector2 input;
    bool jumpRequested;
    bool dashRequested;
    float lastDashTime = -100f;

    void Awake()
    {
        rb = GetComponent<Rigidbody>();
        if (Camera.main != null) cam = Camera.main.transform;
    }

    // Update — читаем клавиатуру (каждый кадр)
    void Update()
    {
        input = LabInput.Move();
        if (LabInput.Down(LabKey.Jump) && IsGrounded()) jumpRequested = true;
        if (LabInput.Down(LabKey.Dash)) dashRequested = true;
    }

    // FixedUpdate — применяем силы (каждый шаг физики)
    void FixedUpdate()
    {
        Vector3 dir = new Vector3(input.x, 0f, input.y);
        if (cam != null)
        {
            Vector3 f = cam.forward; f.y = 0f; f.Normalize();
            Vector3 r = cam.right; r.y = 0f; r.Normalize();
            dir = r * input.x + f * input.y;
        }

        // Постоянная сила: чем дольше держим клавишу, тем быстрее катимся
        rb.AddForce(dir * moveForce, ForceMode.Force);

        // Импульс: мгновенный толчок вверх
        if (jumpRequested)
        {
            rb.AddForce(Vector3.up * jumpImpulse, ForceMode.Impulse);
            jumpRequested = false;
        }

        if (dashRequested)
        {
            DoDash(dir);
            dashRequested = false;
        }
    }

    // ЗАДАНИЕ 3.6 (бонус). Рывок по Shift.
    // 1) Если с прошлого рывка прошло меньше dashCooldown секунд (Time.time - lastDashTime) — выйти.
    // 2) Если dir почти нулевой (dir.sqrMagnitude < 0.01f) — рвануть вперёд камеры: dir = cam.forward без y.
    // 3) rb.AddForce(dir.normalized * dashSpeed, ForceMode.VelocityChange);
    // 4) Запомнить lastDashTime = Time.time;
    void DoDash(Vector3 dir)
    {
        // ваш код здесь
    }

    bool IsGrounded()
    {
        return Physics.Raycast(transform.position, Vector3.down, 0.6f);
    }
}
