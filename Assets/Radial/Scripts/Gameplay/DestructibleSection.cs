using UnityEngine;

public sealed class DestructibleSection : MonoBehaviour
{
    [SerializeField] private Collider2D sectionCollider;
    [SerializeField] private GameObject intactVisual;
    [SerializeField] private GameObject fragmentsRoot;

    private bool _isBroken;
    private PlayerController _player;

    private void Awake()
    {
        intactVisual.SetActive(true);
        fragmentsRoot.SetActive(false);
    }
    
    private void Start()
    {
        _player = PlayerManager.Controller;
    }

    private void Update()
    {
        if (gameObject.name == "Obstacles")
        {
            Debug.Log(gameObject.name + $" {_isBroken || !_player || !sectionCollider}");
            Debug.Log(gameObject.name + $" _isBroken {_isBroken}");
            Debug.Log(gameObject.name + $" !_player {_player == null}");
            Debug.Log(gameObject.name + $" !sectionCollider {sectionCollider == null}");
        }
        
        if (_isBroken || !_player || !sectionCollider)
            return;

        Vector2 holePosition = _player.Position;
        Vector2 nearestPoint = sectionCollider.ClosestPoint(holePosition);
        float radius = _player.AttractionRadius;

        if ((holePosition - nearestPoint).sqrMagnitude <= radius * radius)
            BreakSection();
    }

    private void BreakSection()
    {
        _isBroken = true;
        intactVisual.SetActive(false);
        fragmentsRoot.SetActive(true);
    }
}