using UnityEngine;
using UnityEngine.InputSystem;

public class BounceMarkerController : MonoBehaviour
{
    [Header("Movement")]
    [Tooltip("Movement speed in world units per second.")]
    [Range(1f, 20f)] public float moveSpeed = 6f;

    [Tooltip("Smooth follow speed (higher = more responsive).")]
    [Range(5f, 30f)] public float smoothing = 15f;

    [Header("Pitch Bounds (world space)")]
    [Tooltip("Minimum Z (closest to bowler).")]
    public float minZ = -3f;

    [Tooltip("Maximum Z (closest to batsman).")]
    public float maxZ =  5f;

    [Tooltip("Left/right lateral limit.")]
    public float lateralLimit = 1.2f;

    [Header("Input")]
    [SerializeField] private InputActionReference moveAction;   // Vector2 — WASD / Left Stick

    [Header("Visual")]
    [SerializeField] private Transform markerVisual;   // the ring/circle mesh
    [SerializeField] private float     pulseSpeed  = 2f;
    [SerializeField] private float     pulseAmount = 0.08f;

    private Vector3 _targetPos;
    private float   _baseScale;

    private void Awake()
    {
        _targetPos = transform.position;
        if (markerVisual != null)
            _baseScale = markerVisual.localScale.x;
    }

    private void OnEnable()
    {
        if (moveAction != null) moveAction.action.Enable();
    }

    private void OnDisable()
    {
        if (moveAction != null) moveAction.action.Disable();
    }

    private void Update()
    {
        ReadInput();
        MoveMarker();
        PulseVisual();
    }

    private void ReadInput()
    {
        if (moveAction == null) return;

        Vector2 input = moveAction.action.ReadValue<Vector2>();

        Vector3 delta = new Vector3(input.x, 0f, input.y) * moveSpeed * Time.deltaTime;
        _targetPos += delta;

        // Clamp to pitch bounds
        _targetPos.x = Mathf.Clamp(_targetPos.x, -lateralLimit, lateralLimit);
        _targetPos.z = Mathf.Clamp(_targetPos.z, minZ, maxZ);
        _targetPos.y = transform.position.y;
    }

    private void MoveMarker()
    {
        transform.position = Vector3.Lerp(
            transform.position,
            _targetPos,
            smoothing * Time.deltaTime
        );
    }

    private void PulseVisual()
    {
        if (markerVisual == null) return;
        float pulse = 1f + Mathf.Sin(Time.time * pulseSpeed) * pulseAmount;
        markerVisual.localScale = Vector3.one * (_baseScale * pulse);
    }
    
    private void OnDrawGizmos()
    {
        Gizmos.color = new Color(1f, 0.3f, 0.3f, 0.4f);
        Vector3 center = new Vector3(0f, transform.position.y,
                                     (minZ + maxZ) * 0.5f);
        Vector3 size   = new Vector3(lateralLimit * 2f, 0.02f, maxZ - minZ);
        Gizmos.DrawCube(center, size);
        Gizmos.DrawWireCube(center, size);
    }
}