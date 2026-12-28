using UnityEngine;

public sealed class FinishLane : MonoBehaviour
{
    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.TryGetComponent(out TargetController target))
            target.CompleteLevel();
    }
}