using UnityEngine;
using UnityEngine.XR.ARFoundation;
using System.Collections.Generic;

public class FaceOverlayManager : MonoBehaviour
{
    [Header("AR Face Manager")]
    public ARFaceManager faceManager;

    [Header("Overlay Prefab (Crazy Eyes)")]
    public GameObject overlayPrefab;

    private Dictionary<ARFace, GameObject> overlays = new Dictionary<ARFace, GameObject>();
    private bool overlayVisible = true;

    void OnEnable() => faceManager.facesChanged += OnFacesChanged;
    void OnDisable() => faceManager.facesChanged -= OnFacesChanged;

    void OnFacesChanged(ARFacesChangedEventArgs args)
    {
        // Add overlay to new faces
        foreach (var face in args.added)
        {
            GameObject overlay = Instantiate(overlayPrefab, face.transform);
            overlay.transform.localPosition = Vector3.zero;
            overlay.transform.localRotation = Quaternion.identity;
            overlay.transform.localScale = Vector3.one * 1.02f; // slightly larger for overlay effect
            overlay.SetActive(overlayVisible);
            overlays[face] = overlay;
        }

        // Remove overlays from removed faces
        foreach (var face in args.removed)
        {
            if (overlays.ContainsKey(face))
            {
                Destroy(overlays[face]);
                overlays.Remove(face);
            }
        }
    }

    // Toggle overlay on/off
    public void ToggleOverlay()
    {
        overlayVisible = !overlayVisible;
        foreach (var o in overlays.Values)
            o.SetActive(overlayVisible);
    }
}
