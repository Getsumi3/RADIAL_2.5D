using System;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerController : MonoBehaviour
{
    [Header("Control")]
    [SerializeField] private Camera mainCamera;
    [SerializeField] private float planeZ;
    
    [Header("Interaction Zones")]
    [SerializeField, Min(0f)]  private float attractionRadius = 1.5f;
    [SerializeField, Min(0f)]  private float absorptionRadius = 1f;
    
    [Header("Fever Mode")]
    [SerializeField, Min(1f)] private float feverRadiusMultiplier = 1.5f;

    private bool _feverMode;
    
    public Vector2 Position => new Vector2(transform.position.x, transform.position.y);
    
    public float AttractionRadius =>
        attractionRadius * (_feverMode ? feverRadiusMultiplier : 1f);

    public float AbsorptionRadius =>
        absorptionRadius * (_feverMode ? feverRadiusMultiplier : 1f);

    private void Awake()
    {
        if(!mainCamera) mainCamera = Camera.main;
    }

    private void OnValidate()
    {
        attractionRadius = Mathf.Max(0f, attractionRadius);
        absorptionRadius = Mathf.Clamp(absorptionRadius, 0f, attractionRadius);
    }
    
    void Update()
    {
        if (!mainCamera || !CanGetDragPosition(out Vector2 screenPos)) return;

        Vector3 planeOrigin = new Vector3(0f, 0f, planeZ);
        float depth = Vector3.Dot(planeOrigin - mainCamera.transform.position, mainCamera.transform.forward);
        if(depth <= 0f) return;
        
        Vector3 worldPos = mainCamera.ScreenToWorldPoint(new Vector3(screenPos.x, screenPos.y, depth));
        
        transform.position = new Vector3(worldPos.x, worldPos.y, planeZ);
    }

    private static bool CanGetDragPosition(out Vector2 pos)
    {
        Touchscreen touchscreen = Touchscreen.current;
        if (touchscreen != null && touchscreen.primaryTouch.press.isPressed)
        {
            pos = touchscreen.primaryTouch.position.ReadValue();
            return true;
        }

        Mouse mouse = Mouse.current;
        if (mouse != null && mouse.leftButton.isPressed)
        {
            pos = mouse.position.ReadValue();
            return true;
        }

        pos = default;
        return false;
    }
    
    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.cyan;
        Gizmos.DrawWireSphere(transform.position, attractionRadius);

        Gizmos.color = Color.blue;
        Gizmos.DrawWireSphere(transform.position, absorptionRadius);
    }
    
    public void SetFeverMode(bool isEnabled)
    {
        _feverMode = isEnabled;
    }
}
