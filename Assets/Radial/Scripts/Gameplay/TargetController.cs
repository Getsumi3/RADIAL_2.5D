using UnityEngine;

public sealed class TargetController : MonoBehaviour
{
    [SerializeField, Min(0f)] private float riseSpeed = 0.5f;
    [SerializeField] private float finishY = 6.5f;

    public bool ReachedFinish { get; private set; }
    public bool HasFailed { get; private set; }
    private void Update()
    {
        if (ReachedFinish || HasFailed)
            return;

        Vector3 position = transform.position;
        position.y = Mathf.MoveTowards(
            position.y,
            finishY,
            riseSpeed * Time.deltaTime);

        transform.position = position;
        ReachedFinish = position.y >= finishY;
    }
    
    private void OnTriggerEnter2D(Collider2D other)
    {
        if (!other.TryGetComponent(out FragmentEngine fragment))
            return;

        if (!fragment.IsCaptured)
        {
            HasFailed = true;
            Debug.Log("Balloon hit dangerous debris.");
        }
    }
}