using UnityEngine;

public sealed class DestructibleSection : MonoBehaviour
{
    [SerializeField] private PlayerController player;
    [SerializeField] private Collider2D sectionCollider;
    [SerializeField] private GameObject intactVisual;
    [SerializeField] private GameObject fragmentsRoot;

    private bool isBroken;

    private void Awake()
    {
        intactVisual.SetActive(true);
        fragmentsRoot.SetActive(false);
    }

    private void Update()
    {
        if (isBroken || !player || !sectionCollider)
            return;

        Vector2 holePosition = player.Position;
        Vector2 nearestPoint = sectionCollider.ClosestPoint(holePosition);
        float radius = player.AttractionRadius;

        if ((holePosition - nearestPoint).sqrMagnitude <= radius * radius)
            BreakSection();
    }

    private void BreakSection()
    {
        isBroken = true;
        intactVisual.SetActive(false);
        fragmentsRoot.SetActive(true);
    }
}