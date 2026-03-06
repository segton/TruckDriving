using UnityEngine;
using Cinemachine;

public class CameraModeSwitcher : MonoBehaviour
{
    [Header("Cameras (Virtual)")]
    [SerializeField] private CinemachineVirtualCamera externalCam; // Cam 1
    [SerializeField] private CinemachineVirtualCamera interiorCam; // Cam 2

    [Header("Output Camera (real camera)")]
    [SerializeField] private Camera outputCamera;

    [Header("Culling Masks")]
    [SerializeField] private LayerMask externalCullingMask;
    [SerializeField] private LayerMask interiorCullingMask;

    [Header("HUD")]
    [Tooltip("Truck HUD shown only in External (follow) mode.")]
    [SerializeField] private GameObject truckHudRoot;

    [Header("Mirrors (enable only in Interior mode)")]
    [Tooltip("Preferred: assign the mirror ROOT objects (each root disables its camera + scripts + RT updates).")]
    [SerializeField] private GameObject[] mirrorRoots;

    [Tooltip("Optional: if you can’t disable roots, assign mirror Camera components instead.")]
    [SerializeField] private Camera[] mirrorCameras;

    [Header("Priorities")]
    [SerializeField] private int activePriority = 20;
    [SerializeField] private int inactivePriority = 5;

    void Reset()
    {
        if (!outputCamera) outputCamera = Camera.main;
    }

    void Start()
    {
        if (!outputCamera) outputCamera = Camera.main;
        SetExternal();
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Alpha1)) SetExternal();
        if (Input.GetKeyDown(KeyCode.Alpha2)) SetInterior();
    }

    void SetExternal()
    {
        // Virtual cams
        if (externalCam) externalCam.Priority = activePriority;
        if (interiorCam) interiorCam.Priority = inactivePriority;

        // Output camera culling
        if (outputCamera) outputCamera.cullingMask = externalCullingMask;

        // HUD
        if (truckHudRoot) truckHudRoot.SetActive(true);

        // Mirrors OFF
        SetMirrorsActive(false);
    }

    void SetInterior()
    {
        // Virtual cams
        if (interiorCam) interiorCam.Priority = activePriority;
        if (externalCam) externalCam.Priority = inactivePriority;

        // Output camera culling
        if (outputCamera) outputCamera.cullingMask = interiorCullingMask;

        // HUD
        if (truckHudRoot) truckHudRoot.SetActive(false);

        // Mirrors ON
        SetMirrorsActive(true);
    }

    void SetMirrorsActive(bool active)
    {
        // Best option: disable whole mirror roots
        if (mirrorRoots != null)
        {
            for (int i = 0; i < mirrorRoots.Length; i++)
            {
                if (mirrorRoots[i]) mirrorRoots[i].SetActive(active);
            }
        }

        // Fallback option: enable/disable cameras only
        if (mirrorCameras != null)
        {
            for (int i = 0; i < mirrorCameras.Length; i++)
            {
                if (mirrorCameras[i]) mirrorCameras[i].enabled = active;
            }
        }
    }
}