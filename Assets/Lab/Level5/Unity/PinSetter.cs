using System;
using System.Collections.Generic;
using UnityEngine;

// ЗАДАНИЕ 5.3. Кегли в списке и словарях. Висит на объекте PinRack, кегли — его дочерние объекты.
// Меняйте только строки «// ваш код здесь» и throw под ними.
public class PinSetter : MonoBehaviour
{
    [Tooltip("На сколько градусов должна наклониться кегля, чтобы считаться сбитой")]
    public float fallAngle = 30f;
    [Tooltip("Кегля ниже этой высоты упала с дорожки и тоже считается сбитой")]
    public float fallHeight = -0.3f;

    // Все кегли
    readonly List<Rigidbody> pins = new List<Rigidbody>();
    // Где каждая кегля стояла в начале и как была повёрнута
    readonly Dictionary<Rigidbody, Vector3> startPositions = new Dictionary<Rigidbody, Vector3>();
    readonly Dictionary<Rigidbody, Quaternion> startRotations = new Dictionary<Rigidbody, Quaternion>();

    // Готово: сколько кеглей в списке
    public int PinCount => pins.Count;

    void Start()
    {
        try
        {
            CollectPins();
            RememberPositions();
        }
        catch (NotImplementedException)
        {
            Debug.LogWarning("PinSetter: напишите CollectPins и RememberPositions (задание 5.3).");
        }
    }

    // Заполнить pins всеми кеглями из дочерних объектов: GetComponentsInChildren<Rigidbody>()
    public void CollectPins()
    {
        // ваш код здесь
        throw new NotImplementedException();
    }

    // Для каждой кегли записать её position в startPositions и rotation в startRotations
    public void RememberPositions()
    {
        // ваш код здесь
        throw new NotImplementedException();
    }

    // Кегля сбита, если она выключена (activeSelf), наклонилась больше чем на fallAngle
    // (Vector3.Angle(pin.transform.up, Vector3.up)) или упала ниже fallHeight
    public bool IsDown(Rigidbody pin)
    {
        // ваш код здесь
        throw new NotImplementedException();
    }

    // Сколько кеглей сейчас сбито. Вызывайте IsDown.
    public int CountDown()
    {
        // ваш код здесь
        throw new NotImplementedException();
    }

    // Выключить сбитые кегли (gameObject.SetActive(false)) перед вторым броском фрейма
    public void ClearDownPins()
    {
        // ваш код здесь
        throw new NotImplementedException();
    }

    // Включить все кегли, обнулить скорость (pin.SetVelocity(Vector3.zero))
    // и вращение (pin.angularVelocity = Vector3.zero), вернуть на места из словарей
    // через pin.position и pin.rotation: у кеглей включён Interpolate, transform Unity не заметит
    public void ResetPins()
    {
        // ваш код здесь
        throw new NotImplementedException();
    }
}
