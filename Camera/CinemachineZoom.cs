using UnityEngine;
using Cinemachine;

public class CinemachineZoom : MonoBehaviour
{
    [Header("Target")]
    [SerializeField] private CinemachineVirtualCamera vcam;

    [Header("Zoom Settings")]
    [SerializeField] private float zoomSpeed = 5f;
    [SerializeField] private float minDistance = 5f;   // closest (positive number)
    [SerializeField] private float maxDistance = 18f;  // farthest (positive number)

    [Header("Optional Smoothing")]
    [SerializeField] private float zoomLerpSpeed = 10f;

    private CinemachineOrbitalTransposer orbital;
    private float targetDistance;

    void Awake()
    {
        if (!vcam) vcam = GetComponent<CinemachineVirtualCamera>();

        orbital = vcam.GetCinemachineComponent<CinemachineOrbitalTransposer>();
        if (orbital == null)
        {
            Debug.LogError("[CinemachineZoom] OrbitalTransposer not found on vcam Body.");
            enabled = false;
            return;
        }

        // Follow Offset Z is negative behind the target, store as positive distance.
        targetDistance = Mathf.Clamp(-orbital.m_FollowOffset.z, minDistance, maxDistance);
    }

    void Update()
    {
        float scroll = Input.GetAxis("Mouse ScrollWheel");
        if (Mathf.Abs(scroll) > 0.0001f)
        {
            targetDistance -= scroll * zoomSpeed;
            targetDistance = Mathf.Clamp(targetDistance, minDistance, maxDistance);
        }

        // Smoothly apply
        float currentDistance = -orbital.m_FollowOffset.z;
        float newDistance = Mathf.Lerp(currentDistance, targetDistance, 1f - Mathf.Exp(-zoomLerpSpeed * Time.deltaTime));

        Vector3 offset = orbital.m_FollowOffset;
        offset.z = -newDistance; // keep it behind
        orbital.m_FollowOffset = offset;
    }
}