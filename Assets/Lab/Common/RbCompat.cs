using UnityEngine;

// В Unity 6 rb.velocity переименовали в rb.linearVelocity.
// Эти методы работают в любой версии: rb.GetVelocity() и rb.SetVelocity(v).
public static class RbCompat
{
    public static Vector3 GetVelocity(this Rigidbody rb)
    {
#if UNITY_6000_0_OR_NEWER
        return rb.linearVelocity;
#else
        return rb.velocity;
#endif
    }

    public static void SetVelocity(this Rigidbody rb, Vector3 value)
    {
#if UNITY_6000_0_OR_NEWER
        rb.linearVelocity = value;
#else
        rb.velocity = value;
#endif
    }
}
