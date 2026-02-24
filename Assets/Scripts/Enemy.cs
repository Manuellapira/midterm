// Assets/Scripts/Enemy.cs
using UnityEngine;

[RequireComponent(typeof(Animator))]
public class Enemy : MonoBehaviour
{
    [Header("Debug")]
    public KeyCode toggleAnimKey = KeyCode.K; // change in inspector if you want

    [Header("Audio (optional)")]
    public AudioClip deathClip;
    public AudioSource audioSource;   // auto‑added if left null

    private Animator    animator;
    private Rigidbody[] ragdollRBs;
    private Collider[]  ragdollCols;
    private bool        isDead = false;

    private void Awake()
    {
        animator = GetComponent<Animator>();
        ragdollRBs  = GetComponentsInChildren<Rigidbody>();
        ragdollCols = GetComponentsInChildren<Collider>();

        // root colliders / rigidbodies stay kinematic until we die
        SetRagdoll(false);
        GameManager.Instance?.RegisterEnemy();

        if (audioSource == null) audioSource = gameObject.AddComponent<AudioSource>();
    }

    private void Update()
    {
        // -------------------------
        // DEBUG: press K to toggle the Animator on/off
        // -------------------------
        if (Input.GetKeyDown(toggleAnimKey))
        {
            animator.enabled = !animator.enabled;
            Debug.Log($"{name} Animator {(animator.enabled ? "ENABLED" : "DISABLED")}");
        }
    }

    /// <summary>
    /// Called by the ray‑cast or a grenade explosion.
    /// </summary>
    public void Die()
    {
        if (isDead) return;
        isDead = true;

        // play optional sound
        if (deathClip != null) audioSource.PlayOneShot(deathClip);

        // stop the idle animation BEFORE we turn on physics
        animator.enabled = false;

        // enable rag‑doll physics (gravity + forces)
        SetRagdoll(true);

        GameManager.Instance?.UnregisterEnemy();
    }

    /// <summary>
    /// Enables or disables the rag‑doll.
    /// All child rigidbodies become non‑kinematic & useGravity when `state` is true.
    /// The root capsule/box collider is disabled while rag‑doll is active.
    /// </summary>
    private void SetRagdoll(bool state)
    {
        foreach (Rigidbody rb in ragdollRBs)
        {
            // keep the *root* Rigidbody (the one on the same GameObject as this script) kinematic.
            // All other child rigidbodies become dynamic when we enable the rag‑doll.
            if (rb.gameObject != this.gameObject)
            {
                rb.isKinematic = !state;
                rb.useGravity   = state;          // <-- make the body fall
            }
        }

        foreach (Collider col in ragdollCols)
        {
            // the root collider (capsule/box used for navigation) is disabled when rag‑doll is on
            if (col.gameObject == this.gameObject)
                col.enabled = !state;
            else
                col.enabled = state;
        }
    }
}
