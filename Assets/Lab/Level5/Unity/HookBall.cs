using System.Collections.Generic;
using UnityEngine;

// ЗАДАНИЕ 5.4 (повышенной сложности). Кручёный бросок. Висит на шаре рядом с BallLauncher.
// Шаг 1: Q и E меняют spin, в Start поставьте rb.maxAngularVelocity = 100f.
// Шаг 2: ApplySpin закручивает шар сразу после толчка.
// Шаг 3: в FixedUpdate сила Магнуса уводит вращающийся шар вбок.
[RequireComponent(typeof(Rigidbody))]
public class HookBall : MonoBehaviour
{
    [Tooltip("Наибольшее вращение, рад/с")]
    public float maxSpin = 30f;
    [Tooltip("На сколько меняет вращение одно нажатие Q или E")]
    public float spinStep = 5f;
    [Tooltip("Сила эффекта Магнуса. Начните с 0,01")]
    public float magnus = 0.01f;
    [Tooltip("Где стоит первая кегля: дальше сила Магнуса не действует")]
    public float pinsZ = 16f;
    [Tooltip("★ Конец масляной зоны: только после неё шар начинает заворачивать")]
    public float oilEndZ = 10f;

    // Выбранное вращение (его показывает табло). Плюс — вправо, минус — влево.
    public float spin;

    Rigidbody rb;
    BallLauncher launcher;

    void Start()
    {
        rb = GetComponent<Rigidbody>();
        launcher = GetComponent<BallLauncher>();
        // ваш код здесь (шаг 1: rb.maxAngularVelocity)
    }

    void Update()
    {
        if (launcher != null && launcher.IsLaunched) return;
        // ваш код здесь (шаг 1: Q — LabInput.Down(LabKey.Push), E — LabInput.Down(LabKey.Pull);
        // spin не должен выходить за пределы от -maxSpin до maxSpin)
    }

    // Шаг 2. BallLauncher вызывает его сразу после толчка.
    // rb.AddTorque(Vector3.up * spin, ForceMode.VelocityChange)
    public void ApplySpin()
    {
        // ваш код здесь
    }

    void FixedUpdate()
    {
        // ваш код здесь (шаг 3: пока launcher.IsLaunched и шар не доехал до pinsZ,
        // сила = magnus * Vector3.Cross(new Vector3(0, rb.angularVelocity.y, 0), rb.GetVelocity()))
    }

    // ★★ БОНУС. Где будет шар через steps шагов по Time.fixedDeltaTime (без трения).
    public List<Vector3> PredictPath(Vector3 start, Vector3 velocity, float spin, int steps)
    {
        var path = new List<Vector3> { start };
        // ваш код здесь
        return path;
    }
}
