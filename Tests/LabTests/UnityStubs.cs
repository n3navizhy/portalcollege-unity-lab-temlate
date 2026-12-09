// Заглушки, чтобы код уровней 1–2 собирался без Unity,
// даже если студент оставил в нём Debug.Log или Mathf.
namespace UnityEngine
{
    public static class Debug
    {
        public static void Log(object message) { }
        public static void LogWarning(object message) { }
        public static void LogError(object message) { }
    }

    public static class Mathf
    {
        public static float Abs(float v) => System.Math.Abs(v);
        public static int Abs(int v) => System.Math.Abs(v);
        public static float Max(float a, float b) => System.Math.Max(a, b);
        public static int Max(int a, int b) => System.Math.Max(a, b);
        public static float Min(float a, float b) => System.Math.Min(a, b);
        public static int Min(int a, int b) => System.Math.Min(a, b);
        public static float Sqrt(float v) => (float)System.Math.Sqrt(v);
        public static float Round(float v) => (float)System.Math.Round(v);
        public static int RoundToInt(float v) => (int)System.Math.Round(v);
        public static int FloorToInt(float v) => (int)System.Math.Floor(v);
        public static int CeilToInt(float v) => (int)System.Math.Ceiling(v);
        public static float Clamp(float v, float min, float max) => v < min ? min : (v > max ? max : v);
        public static int Clamp(int v, int min, int max) => v < min ? min : (v > max ? max : v);
    }
}
