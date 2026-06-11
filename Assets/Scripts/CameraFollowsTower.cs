using UnityEngine;

public class CameraFollowTower : MonoBehaviour
{
    [Header("Target Tracking")]
    [Tooltip("Drag your SpawnerRoot GameObject here!")]
    public Transform spawnerTarget;

    [Header("Movement Settings")]
    [SerializeField] private float smoothTime = 0.2f;
    [Tooltip("Adjust this to move the camera up or down slightly to frame the scene perfectly.")]
    [SerializeField] private float verticalOffset = -2.0f;

    private Vector3 _velocity = Vector3.zero;

    private void LateUpdate()
    {
        if (spawnerTarget == null) return;

        // Directly link camera target Y to the spawner target Y position plus our offset
        float targetY = spawnerTarget.position.y + verticalOffset;

        // Smoothly follow the spawner UP and DOWN flawlessly
        Vector3 targetPosition = new Vector3(transform.position.x, targetY, transform.position.z);
        transform.position = Vector3.SmoothDamp(transform.position, targetPosition, ref _velocity, smoothTime);
    }
}