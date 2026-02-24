// Assets/Scripts/MouseSelector.cs
using UnityEngine;
using UnityEngine.InputSystem;

public sealed class MouseSelector : MonoBehaviour
{
    private Camera cam;

    private void Awake()
    {
        cam = Camera.main;
    }

    private void Update()
    {
        // No mouse? (e.g. when running in the editor without a device)
        if (Mouse.current == null) return;

        // Left‑click this frame?
        if (!Mouse.current.leftButton.wasPressedThisFrame) return;

        // Build a ray from the mouse position
        Ray ray = cam.ScreenPointToRay(Mouse.current.position.ReadValue());

        // Did we hit something?
        if (!Physics.Raycast(ray, out RaycastHit hit)) return;

        // Look for a RagdollController on the hit object or its parents
        var ragdoll = hit.collider.GetComponentInParent<RagdollController>();
        if (ragdoll == null) return;

        // Turn the enemy into a ragdoll
        ragdoll.EnableRagdoll();
    }
}