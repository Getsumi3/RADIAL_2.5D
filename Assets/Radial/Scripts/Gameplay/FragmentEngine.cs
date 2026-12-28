using UnityEngine;

public sealed class FragmentEngine : MonoBehaviour
{
    [Header("Movement")]
    [SerializeField] private Vector2 initialVelocity;
    [SerializeField, Min(0f)] private float attractionAcceleration = 12f;
    [SerializeField, Min(0f)] private float maxSpeed = 7f;
    [SerializeField, Min(0f)] private float damping = 0.35f;
    [SerializeField, Min(0f)] private float outsideDamping = 3f;

    [Header("Spin")]
    [SerializeField, Min(0f)] private float minSpinSpeed = 45f;
    [SerializeField, Min(0f)] private float maxSpinSpeed = 180f;
    [SerializeField, Min(0f)] private float spinDamping = 2f;

    [Header("Absorption")]
    [SerializeField, Min(0.01f)] private float absorptionDuration = 0.35f;
    [SerializeField, Min(0f)] private float absorptionMoveSpeed = 6f;

    private PlayerController _player;
    private Vector2 _velocity;
    private Vector3 _angularVelocity;
    private bool _hasStartedSpinning;
    private bool _isCaptured;
    private float _captureTimer;
    private Vector3 _scaleAtCapture;
    private Transform _vfx;

    public Vector2 Velocity => _velocity;
    public bool IsCaptured => _isCaptured;

    private void Awake()
    {
        _velocity = initialVelocity;
        _vfx = transform.GetChild(0);
    }

    private void Start()
    {
        _player = PlayerManager.Controller;
    }

    private void LateUpdate()
    {
        if (!_player)
            return;

        float deltaTime = Time.deltaTime;
        if (deltaTime <= 0f)
            return;

        if (_isCaptured)
        {
            UpdateAbsorption(deltaTime);
            return;
        }

        Vector2 position = new Vector2(transform.position.x, transform.position.y);
        Vector2 toPlayer = _player.Position - position;
        float distance = toPlayer.magnitude;

        if (distance <= _player.AbsorptionRadius)
        {
            BeginAbsorption();
            UpdateAbsorption(deltaTime);
            return;
        }

        bool insideAttractionZone = distance <= _player.AttractionRadius;

        if (insideAttractionZone && distance > 0f)
        {
            if (!_hasStartedSpinning)
                BeginRandomSpin();

            _velocity += (toPlayer / distance) * attractionAcceleration * deltaTime;
            _velocity *= Mathf.Exp(-damping * deltaTime);
        }
        else
        {
            _velocity *= Mathf.Exp(-outsideDamping * deltaTime);

            if (_hasStartedSpinning)
                _angularVelocity *= Mathf.Exp(-spinDamping * deltaTime);
        }

        _velocity = Vector2.ClampMagnitude(_velocity, maxSpeed);

        transform.position += new Vector3(
            _velocity.x * deltaTime,
            _velocity.y * deltaTime,
            0f);

        ApplyVisualSpin(deltaTime);
    }

    private void BeginRandomSpin()
    {
        float speed = Random.Range(minSpinSpeed, maxSpinSpeed);
        _angularVelocity = Random.onUnitSphere * speed;
        _hasStartedSpinning = true;
    }

    private void ApplyVisualSpin(float deltaTime)
    {
        if (_vfx != null && _hasStartedSpinning)
            _vfx.Rotate(_angularVelocity * deltaTime, Space.Self);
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
            _player.Position.x,
            _player.Position.y,
            transform.position.z);

        transform.position = Vector3.MoveTowards(
            transform.position,
            targetPosition,
            absorptionMoveSpeed * deltaTime);

        ApplyVisualSpin(deltaTime);

        transform.localScale = Vector3.Lerp(
            _scaleAtCapture,
            Vector3.zero,
            easedProgress);

        if (progress >= 1f)
            gameObject.SetActive(false);
    }
}