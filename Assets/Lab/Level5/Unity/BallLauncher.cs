using System;
using System.Collections.Generic;
using UnityEngine;

// ЗАДАНИЕ 5.3. Бросок шара силой. Висит на шаре.
// A/D — прицел, держите пробел — набор силы, отпустите — бросок.
// Ваша часть — методы Aim и Launch. Остальное готово.
[RequireComponent(typeof(Rigidbody))]
public class BallLauncher : MonoBehaviour
{
    [Tooltip("Насколько шар может сдвинуться от центра дорожки")]
    public float laneHalfWidth = 0.4f;
    public float aimSpeed = 0.8f;
    [Tooltip("Наибольшая сила броска")]
    public float maxPower = 60f;
    [Tooltip("Как быстро набирается сила, пока зажат пробел")]
    public float chargeSpeed = 40f;

    // Набранная сила (её показывает табло)
    [HideInInspector] public float power;
    // Контроллер запрещает бросок, пока считает очки
    [HideInInspector] public bool canLaunch = true;

    public bool IsLaunched { get; private set; }
    public Rigidbody Body => rb;

    Rigidbody rb;
    Vector3 startPosition;
    static readonly HashSet<string> warned = new HashSet<string>();

    void Awake()
    {
        rb = GetComponent<Rigidbody>();
        startPosition = transform.position;
        rb.isKinematic = true;   // до броска шар не подчиняется физике
    }

    void Update()
    {
        if (IsLaunched || !canLaunch) return;

        float dx = LabInput.Move().x * aimSpeed * Time.deltaTime;
        if (dx != 0f) TryRun(() => Aim(dx), "Aim");

        if (LabInput.Held(LabKey.Jump))
        {
            power = Mathf.Min(maxPower, power + chargeSpeed * Time.deltaTime);
        }
        else if (power > 0f)
        {
            float p = power;
            power = 0f;
            if (TryRun(() => Launch(p), "Launch"))
            {
                IsLaunched = true;
                var hook = GetComponent<HookBall>();
                if (hook != null) hook.ApplySpin();
            }
        }
    }

    // Сдвинуть шар по x на dx, но не дальше края: Mathf.Clamp(x, -laneHalfWidth, laneHalfWidth)
    // Двигайте через rb.position: у шара включён Interpolate, и Unity не замечает
    // изменений transform.position (так же сделано в ResetBall ниже)
    public void Aim(float dx)
    {
        // ваш код здесь
        throw new NotImplementedException();
    }

    // Выключить rb.isKinematic и толкнуть шар вперёд:
    // rb.AddForce(Vector3.forward * power, ForceMode.Impulse)
    public void Launch(float power)
    {
        // ваш код здесь
        throw new NotImplementedException();
    }

    // Готово: вернуть шар на старт (вызывает контроллер после каждого броска)
    public void ResetBall()
    {
        if (!rb.isKinematic)
        {
            rb.SetVelocity(Vector3.zero);
            rb.angularVelocity = Vector3.zero;
        }
        rb.isKinematic = true;
        rb.position = startPosition;
        rb.rotation = Quaternion.identity;
        transform.position = startPosition;
        transform.rotation = Quaternion.identity;
        IsLaunched = false;
        power = 0f;
    }

    bool TryRun(Action action, string method)
    {
        try
        {
            action();
            return true;
        }
        catch (NotImplementedException)
        {
            if (warned.Add(method))
                Debug.LogWarning("BallLauncher." + method + " ещё не написан (задание 5.3).");
            return false;
        }
    }
}
