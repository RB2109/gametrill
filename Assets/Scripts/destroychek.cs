using UnityEngine;
using System.Diagnostics;

public class DestroyTracer : MonoBehaviour
{
    void OnDestroy()
    {
        var st = new StackTrace(true);
        UnityEngine.Debug.Log($"[DestroyTracer] {gameObject.name} destroyed at frame {Time.frameCount}\nStackTrace:\n{st}");
    }
}
