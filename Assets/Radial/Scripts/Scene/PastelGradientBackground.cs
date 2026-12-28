using System;
using UnityEngine;
using System.Collections;
using Object = UnityEngine.Object;

[ExecuteAlways]
[RequireComponent(typeof(SpriteRenderer))]
public class PastelGradientBackground : MonoBehaviour
{
    [Header("Gradient Colors")] public Color bottomColor = new Color32(184, 228, 245, 255);
    public Color middleColor = new Color32(211, 211, 248, 255);
    public Color topColor = new Color32(245, 213, 235, 255);

    [Header("Texture Settings")] [Min(2)] public int textureHeight = 256;

    private SpriteRenderer _spriteRenderer;
    private Texture2D _generatedTexture;
    private Sprite _generatedSprite;

    private Coroutine _transitionRoutine;
    private Camera _camera;

    private void Awake()
    {
        _camera = Camera.main;
    }

    void OnEnable()
    {
        RefreshGradient();
    }

    void OnValidate()
    {
#if UNITY_EDITOR
        if (!Application.isPlaying)
        {
            UnityEditor.EditorApplication.delayCall -= DelayedRefresh;
            UnityEditor.EditorApplication.delayCall += DelayedRefresh;
            return;
        }
#endif
        RefreshGradient();
    }

#if UNITY_EDITOR
    void DelayedRefresh()
    {
        if (this == null || !isActiveAndEnabled)
            return;

        RefreshGradient();
    }
#endif

    void RefreshGradient()
    {
        if (!isActiveAndEnabled)
            return;

        _spriteRenderer = GetComponent<SpriteRenderer>();

        if (_spriteRenderer == null)
            return;

        int height = Mathf.Max(2, textureHeight);

        Texture2D texture = new Texture2D(
            2,
            height,
            TextureFormat.RGBA32,
            false
        );

        texture.name = "Generated_SkyGradient";
        texture.wrapMode = TextureWrapMode.Clamp;
        texture.filterMode = FilterMode.Bilinear;
        texture.hideFlags = HideFlags.DontSave;

        Sprite sprite = Sprite.Create(
            texture,
            new Rect(0, 0, 2, height),
            new Vector2(0.5f, 0.5f),
            100f
        );

        sprite.name = "Generated_SkyGradient_Sprite";
        sprite.hideFlags = HideFlags.DontSave;

        Sprite oldSprite = _generatedSprite;
        Texture2D oldTexture = _generatedTexture;

        _generatedSprite = sprite;
        _generatedTexture = texture;

        _spriteRenderer.sprite = sprite;
        _spriteRenderer.sortingOrder = -100;

        UpdateGradientTexture();

        if (oldSprite != null)
            DestroyGenerated(oldSprite);

        if (oldTexture != null)
            DestroyGenerated(oldTexture);

        UpdatePositionAndScale();
    }

    void UpdateGradientTexture()
    {
        if (_generatedTexture == null)
            return;

        int height = _generatedTexture.height;

        for (int y = 0; y < height; y++)
        {
            float t = (float)y / (height - 1);

            Color color = t < 0.5f
                ? Color.Lerp(bottomColor, middleColor, t * 2f)
                : Color.Lerp(middleColor, topColor, (t - 0.5f) * 2f);

            _generatedTexture.SetPixel(0, y, color);
            _generatedTexture.SetPixel(1, y, color);
        }

        _generatedTexture.Apply();
    }

    public void TransitionToTheme(
        Color targetBottom,
        Color targetMiddle,
        Color targetTop,
        float duration = 3f)
    {
        if (!Application.isPlaying)
            return;

        if (_generatedTexture == null)
            RefreshGradient();

        if (_transitionRoutine != null)
            StopCoroutine(_transitionRoutine);

        _transitionRoutine = StartCoroutine(
            TransitionRoutine(
                targetBottom,
                targetMiddle,
                targetTop,
                duration
            )
        );
    }

    IEnumerator TransitionRoutine(
        Color targetBottom,
        Color targetMiddle,
        Color targetTop,
        float duration)
    {
        Color startBottom = bottomColor;
        Color startMiddle = middleColor;
        Color startTop = topColor;

        float elapsed = 0f;

        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;

            float t = Mathf.Clamp01(elapsed / duration);

            // Smooth transition.
            t = Mathf.SmoothStep(0f, 1f, t);

            bottomColor = Color.Lerp(startBottom, targetBottom, t);
            middleColor = Color.Lerp(startMiddle, targetMiddle, t);
            topColor = Color.Lerp(startTop, targetTop, t);

            UpdateGradientTexture();

            yield return null;
        }

        bottomColor = targetBottom;
        middleColor = targetMiddle;
        topColor = targetTop;

        UpdateGradientTexture();

        _transitionRoutine = null;
    }

    void LateUpdate()
    {
        UpdatePositionAndScale();
    }

    void UpdatePositionAndScale()
    {
        if (_camera == null || !_camera.orthographic || _generatedSprite == null)
            return;

        float viewHeight = _camera.orthographicSize * 2f;
        float viewWidth = viewHeight * _camera.aspect;

        transform.position = new Vector3(
            _camera.transform.position.x,
            _camera.transform.position.y,
            5f
        );

        transform.localScale = new Vector3(
            viewWidth / _generatedSprite.bounds.size.x,
            viewHeight / _generatedSprite.bounds.size.y,
            1f
        );
    }

    void OnDisable()
    {
#if UNITY_EDITOR
        UnityEditor.EditorApplication.delayCall -= DelayedRefresh;
#endif

        if (_transitionRoutine != null)
            StopCoroutine(_transitionRoutine);

        if (_spriteRenderer != null &&
            _spriteRenderer.sprite == _generatedSprite)
        {
            _spriteRenderer.sprite = null;
        }

        if (_generatedSprite != null)
            DestroyGenerated(_generatedSprite);

        if (_generatedTexture != null)
            DestroyGenerated(_generatedTexture);

        _generatedSprite = null;
        _generatedTexture = null;
        _transitionRoutine = null;
    }

    void DestroyGenerated(Object obj)
    {
        if (obj == null)
            return;

        if (Application.isPlaying)
            Destroy(obj);
        else
            DestroyImmediate(obj);
    }
}