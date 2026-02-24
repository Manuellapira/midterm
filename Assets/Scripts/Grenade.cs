// Assets/Scripts/Grenade.cs
using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
public class Grenade : MonoBehaviour
{
    public float explosionRadius = 5f;
    public float explosionForce  = 700f;
    public float delay           = 3f;          // safety timer
    public LayerMask affectLayers = ~0;         // which layers are affected
    public ParticleSystem explosionVFX;        // optional

    private bool exploded = false;

    private void Start() => Invoke(nameof(Explode), delay);

    // Explode as soon as we hit any collider
    private void OnCollisionEnter(Collision _) => Explode();

    private void Explode()
    {
        if (exploded) return;
        exploded = true;

        // VFX (optional)
        if (explosionVFX != null)
        {
            var ps = Instantiate(explosionVFX, transform.position, Quaternion.identity);
            ps.Play();
            Destroy(ps.gameObject, ps.main.duration + ps.main.startLifetime.constantMax);
        }

        // Damage + physics
        Collider[] hits = Physics.OverlapSphere(transform.position, explosionRadius, affectLayers);
        foreach (var col in hits)
        {
            var ragdoll = col.GetComponentInParent<RagdollController>();
            if (ragdoll != null) ragdoll.EnableRagdoll();

            var rb = col.attachedRigidbody;
            if (rb != null) rb.AddExplosionForce(explosionForce, transform.position, explosionRadius);
        }

        Destroy(gameObject);
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = new Color(1f, 0.5f, 0f, 0.35f);
        Gizmos.DrawSphere(transform.position, explosionRadius);
    }
}