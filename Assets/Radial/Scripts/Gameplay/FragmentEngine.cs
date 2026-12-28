using UnityEngine;

public sealed class FragmentEngine : MonoBehaviour
{
    [Header("References")] [SerializeField]
    private PlayerController playerController;

    [Header("Movement")] [SerializeField] private Vector2 initialVelocity;
    [SerializeField, Min(0f)] private float attractionAcceleration = 12f;
    [SerializeField, Min(0f)] private float maxSpeed = 7f;
    [SerializeField, Min(0f)] private float damping = 0.35f;
    [SerializeField, Min(0f)] private float outsideDamping = 3f;

    [Header("Absorption")] [SerializeField, Min(0.01f)]
    private float absorptionDuration = 0.35f;

    [SerializeField, Min(0f)] private float absorptionMoveSpeed = 6f;

    private Vector2 _velocity;
    private bool _isCaptured;
    private float _captureTimer;
    private Vector3 _scaleAtCapture;

    public Vector2 Velocity => _velocity;
    public bool IsCaptured => _isCaptured;

    private void Awake()
    {
        _velocity = initialVelocity;
    }

    private void LateUpdate()
    {
        if (!playerController) return;

        float deltaTime = Time.deltaTime;
        if (deltaTime <= 0f) return;

        if (_isCaptured)
        {
            UpdateAbsorption(deltaTime);
            return;
        }

        Vector2 position = new Vector2(transform.position.x, transform.position.y);
        Vector2 toPlayer = playerController.Position - position;
        float distance = toPlayer.magnitude;

        if (distance <= playerController.AbsorptionRadius)
        {
            BeginAbsorption();
            UpdateAbsorption(deltaTime);
            return;
        }

        bool insideAttractionZone = distance <= playerController.AttractionRadius;

        if (insideAttractionZone && distance > 0f)
        {
            _velocity += (toPlayer / distance) * attractionAcceleration * deltaTime;
            _velocity *= Mathf.Exp(-damping * deltaTime);
        }
        else
        {
            _velocity *= Mathf.Exp(-outsideDamping * deltaTime);
        }

        _velocity = Vector2.ClampMagnitude(_velocity, maxSpeed);

        transform.position += new Vector3(
            _velocity.x * deltaTime,
            _velocity.y * deltaTime,
            0f);
    }

    private void BeginAbsorption()
    {
        _isCaptured = true;
        _captureTimer = 0f;
        _scaleAtCapture = transform.localScale;
    }

    private void UpdateAbsorption(float deltaTime)
    {
        _captureTimer += deltaTime;
        float progress = Mathf.Clamp01(_captureTimer / absorptionDuration);
        float easedProgress = Mathf.SmoothStep(0f, 1f, progress);

        Vector3 targetPosition = new Vector3(
            playerController.Position.x,
            playerController.Position.y,
            transform.position.z);

        transform.position = Vector3.MoveTowards(
            transform.position,
            targetPosition,
            absorptionMoveSpeed * deltaTime);

        transform.localScale = Vector3.Lerp(
            _scaleAtCapture,
            Vector3.zero,
            easedProgress);

        if (progress >= 1f)
            gameObject.SetActive(false);
    }
}