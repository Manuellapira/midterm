// Assets/Scripts/PlayerController.cs
using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(CharacterController))]
public class PlayerController : MonoBehaviour
{
    [Header("Movement")]
    public float moveSpeed = 5f;
    public float lookSensitivity = 2f;

    [Header("Camera")]
    public Camera fpsCamera;
    private float xRotation;

    [Header("Grenade & Shooting")]
    public GameObject grenadePrefab;
    public Transform grenadeSpawnPoint;
    public float grenadeForce = 15f;
    public float shootDistance = 100f;

    private CharacterController controller;
    private Vector2 moveInput;
    private Vector2 lookInput;

    private void Awake()
    {
        controller = GetComponent<CharacterController>();
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    private void Update()
    {
        HandleMovement();
        HandleLook();
        HandleActions();
    }

    private void HandleMovement()
    {
        moveInput = Vector2.zero;
        if (Keyboard.current.wKey.isPressed) moveInput.y += 1;
        if (Keyboard.current.sKey.isPressed) moveInput.y -= 1;
        if (Keyboard.current.aKey.isPressed) moveInput.x -= 1;
        if (Keyboard.current.dKey.isPressed) moveInput.x += 1;

        Vector3 move = transform.right * moveInput.x + transform.forward * moveInput.y;
        controller.Move(move * (moveSpeed * Time.deltaTime));
    }

    private void HandleLook()
    {
        if (Mouse.current != null)
        {
            Vector2 delta = Mouse.current.delta.ReadValue() * lookSensitivity;
            xRotation -= delta.y * Time.deltaTime;
            xRotation = Mathf.Clamp(xRotation, -90f, 90f);
            fpsCamera.transform.localRotation = Quaternion.Euler(xRotation, 0f, 0f);
            transform.Rotate(Vector3.up * (delta.x * Time.deltaTime));
        }
    }

    private void HandleActions()
    {
        if (Mouse.current.leftButton.wasPressedThisFrame)
            Shoot();

        if (Keyboard.current.gKey.wasPressedThisFrame)
            ThrowGrenade();
    }

    private void Shoot()
    {
        // Ray straight through the centre of the screen
        Ray ray = fpsCamera.ViewportPointToRay(new Vector3(0.5f, 0.5f, 0f));

        // Ignore trigger colliders (ground, pickups, etc.)
        if (Physics.Raycast(ray, out RaycastHit hit, shootDistance,
                ~0, // all layers
                QueryTriggerInteraction.Ignore))
        {
            // Find the Enemy component on this object or any of its parents
            Enemy enemy = hit.collider.GetComponentInParent<Enemy>();
            if (enemy != null)
                enemy.Die();
        }
    }


    private void ThrowGrenade()
    {
        if (grenadePrefab == null || grenadeSpawnPoint == null) return;

        GameObject grenade = Instantiate(grenadePrefab, grenadeSpawnPoint.position, Quaternion.identity);
        Rigidbody rb = grenade.GetComponent<Rigidbody>();
        if (rb != null)
            rb.AddForce(fpsCamera.transform.forward * grenadeForce, ForceMode.VelocityChange);
    }
}