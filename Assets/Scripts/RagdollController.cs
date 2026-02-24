// Assets/Scripts/RagdollController.cs
using UnityEngine;

[RequireComponent(typeof(Animator))]
public sealed class RagdollController : MonoBehaviour
{
    [Header("Debug")]
    public KeyCode toggleAnimKey = KeyCode.K; // press K while running to toggle the Animator

    private Animator          animator;
    private Rigidbody[]       boneRigidbodies;
    private bool              isDead = false;

    // -----------------------------------------------------------------
    //  Register / unregister with GameManager
    // -----------------------------------------------------------------
    private void Awake()
    {
        animator         = GetComponent<Animator>();
        boneRigidbodies = GetComponentsInChildren<Rigidbody>(true);
        DisableRagdoll();                         // start in animated mode
        GameManager.Instance?.RegisterEnemy();    // let the manager know we exist
    }

    private void OnDestroy()
    {
        // Safety – if the object is destroyed while still alive we must decrement the counter.
        if (!isDead) GameManager.Instance?.UnregisterEnemy();
    }

    // -----------------------------------------------------------------
    //  Debug – press K to turn the Animator on/off and see the effect
    // -----------------------------------------------------------------
    private void Update()
    {
        if (Input.GetKeyDown(toggleAnimKey))
        {
            animator.enabled = !animator.enabled;
            Debug.Log($"{name} Animator {(animator.enabled ? "ENABLED" : "DISABLED")}");
        }
    }

    // -----------------------------------------------------------------
    //  Public API – called by MouseSelector, Grenade or any other script
    // -----------------------------------------------------------------
    public void EnableRagdoll()
    {
        if (isDead) return;          // prevent double‑trigger
        isDead = true;

        // Stop the idle animation first
        animator.enabled = false;

        // Enable physics on all bone rigidbodies (except the root)
        foreach (var rb in boneRigidbodies)
        {
            if (rb.gameObject == gameObject) continue; // skip the root collider / rigidbody
            rb.isKinematic = false;
            rb.useGravity   = true;
        }

        // Tell the GameManager we are dead
     }

    // -----------------------------------------------------------------
    //  Internal helpers
    // -----------------------------------------------------------------
    private void DisableRagdoll()
    {
        // All bones become kinematic and non‑gravity so the animated pose works
        foreach (var rb in boneRigidbodies)
        {
            if (rb.gameObject == gameObject) continue;
            rb.isKinematic = true;
            rb.useGravity   = false;
        }
    }
}
