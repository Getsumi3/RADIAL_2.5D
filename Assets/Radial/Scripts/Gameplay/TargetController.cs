using UnityEngine;

public sealed class TargetController : MonoBehaviour
{
    [SerializeField, Min(0f)] private float riseSpeed = 2.5f;
    private bool _isRunning;
    public bool ReachedFinish { get; private set; }
    public bool HasFailed { get; private set; }

    private void Update()
    {
        if (!_isRunning || ReachedFinish || HasFailed)
            return;

        transform.position += Vector3.up * (riseSpeed * Time.deltaTime);
    }
    
    public void BeginRun()
    {
        if (!HasFailed && !ReachedFinish)
            _isRunning = true;
    }

    public void CompleteLevel()
    {
        if (HasFailed)
            return;

        ReachedFinish = true;
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (!other.TryGetComponent(out FragmentEngine fragment))
            return;

        if (!fragment.IsCaptured)
        {
            HasFailed = true;
        }
    }
}