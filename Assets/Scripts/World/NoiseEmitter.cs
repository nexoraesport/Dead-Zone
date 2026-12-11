using System;
using UnityEngine;

/// <summary>Gameplay sound stimulus. Call Emit from doors, dropped objects, or scripted events.</summary>
public sealed class NoiseEmitter : MonoBehaviour
{
    public static event Action<Vector3, float> NoiseEmitted;

    public void Emit(float radius)
    {
        if (radius <= 0f)
            return;

        NoiseEmitted?.Invoke(transform.position, radius);
    }
}
