
using UnityEngine;
using System.Collections;

[DefaultExecutionOrder(100)]
public class CloudSpawner : MonoBehaviour
{
    [Header("References")]
    public Camera mainCamera;
    public Transform[] clouds;

    [Header("Cloud Spawning")]
    public float minVerticalSpacing = 2.5f;
    public float maxVerticalSpacing = 4f;
    public float recycleMargin = 2f;
    public float horizontalPadding = 0.5f;
    public float spawnMargin = 1.5f;

    [Header("Cloud Drift")]
    public float driftDistance = 0.25f;
    public float minDriftSpeed = 0.2f;
    public float maxDriftSpeed = 0.4f;

    private float[] _cloudBaseX;
    private float[] _cloudDriftSpeed;
    private float[] _cloudDriftPhase;

    private SpriteRenderer[] _cloudRenderers;

    private Color _currentCloudColor = Color.white;
    private Coroutine _colorTransition;

    void Start()
    {
        if (mainCamera == null)
            mainCamera = Camera.main;

        _cloudRenderers = new SpriteRenderer[clouds.Length];

        for (int i = 0; i < clouds.Length; i++)
        {
            if (clouds[i] != null)
            {
                _cloudRenderers[i] =
                    clouds[i].GetComponentInChildren<SpriteRenderer>();

                if (_cloudRenderers[i] != null)
                    _cloudRenderers[i].color = _currentCloudColor;
            }
        }

        _cloudBaseX = new float[clouds.Length];
        _cloudDriftSpeed = new float[clouds.Length];
        _cloudDriftPhase = new float[clouds.Length];

        for (int i = 0; i < clouds.Length; i++)
        {
            if (clouds[i] == null)
                continue;

            _cloudBaseX[i] = clouds[i].position.x;

            _cloudDriftSpeed[i] = Random.Range(
                minDriftSpeed,
                maxDriftSpeed
            );

            _cloudDriftPhase[i] =
                Random.Range(0f, Mathf.PI * 2f);
        }
    }

    public void TransitionCloudColor(Color targetColor, float duration = 3f)
    {
        if (!Application.isPlaying)
            return;

        if (_colorTransition != null)
            StopCoroutine(_colorTransition);

        _colorTransition = StartCoroutine(
            TransitionCloudColorRoutine(targetColor, duration)
        );
    }

    IEnumerator TransitionCloudColorRoutine(
        Color targetColor,
        float duration)
    {
        Color startColor = _currentCloudColor;

        float elapsed = 0f;

        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;

            float t = Mathf.Clamp01(elapsed / duration);
            t = Mathf.SmoothStep(0f, 1f, t);

            _currentCloudColor = Color.Lerp(
                startColor,
                targetColor,
                t
            );

            ApplyCloudColor();

            yield return null;
        }

        _currentCloudColor = targetColor;
        ApplyCloudColor();

        _colorTransition = null;
    }

    void ApplyCloudColor()
    {
        if (_cloudRenderers == null)
            return;

        for (int i = 0; i < _cloudRenderers.Length; i++)
        {
            if (_cloudRenderers[i] != null)
                _cloudRenderers[i].color = _currentCloudColor;
        }
    }

    void LateUpdate()
    {
        if (mainCamera == null || !mainCamera.orthographic)
            return;

        float cameraBottom =
            mainCamera.transform.position.y -
            mainCamera.orthographicSize;

        for (int i = 0; i < clouds.Length; i++)
        {
            if (clouds[i] == null || _cloudRenderers[i] == null)
                continue;

            float cloudBottom = _cloudRenderers[i].bounds.min.y;

            if (cloudBottom < cameraBottom - recycleMargin)
                RecycleCloud(i);
        }

        for (int i = 0; i < clouds.Length; i++)
        {
            if (clouds[i] == null)
                continue;

            float offset = Mathf.Sin(
                Time.time * _cloudDriftSpeed[i] +
                _cloudDriftPhase[i]
            ) * driftDistance;

            Vector3 position = clouds[i].position;
            position.x = _cloudBaseX[i] + offset;
            clouds[i].position = position;
        }
    }

    void RecycleCloud(int cloudIndex)
    {
        float highestY = float.MinValue;

        for (int i = 0; i < clouds.Length; i++)
        {
            if (i == cloudIndex || clouds[i] == null)
                continue;

            highestY = Mathf.Max(
                highestY,
                clouds[i].position.y
            );
        }

        if (highestY == float.MinValue)
            highestY = mainCamera.transform.position.y;

        float cameraTop =
            mainCamera.transform.position.y +
            mainCamera.orthographicSize;

        float cloudHalfHeight =
            _cloudRenderers[cloudIndex].bounds.extents.y;

        float spacingY = highestY +
            Random.Range(minVerticalSpacing, maxVerticalSpacing);

        float aboveCameraY =
            cameraTop + cloudHalfHeight + spawnMargin;

        float newY = Mathf.Max(spacingY, aboveCameraY);

        float cameraHalfWidth =
            mainCamera.orthographicSize * mainCamera.aspect;

        float cloudHalfWidth =
            _cloudRenderers[cloudIndex].bounds.extents.x;

        float minX = -cameraHalfWidth - cloudHalfWidth * 0.75f;
        float maxX = cameraHalfWidth + cloudHalfWidth * 0.75f;

        float newX = Random.Range(minX, maxX);

        Vector3 newPosition = clouds[cloudIndex].position;
        newPosition.x = mainCamera.transform.position.x + newX;
        newPosition.y = newY;

        clouds[cloudIndex].position = newPosition;
        _cloudBaseX[cloudIndex] = newPosition.x;
    }

    void OnDisable()
    {
        if (_colorTransition != null)
        {
            StopCoroutine(_colorTransition);
            _colorTransition = null;
        }
    }
}
