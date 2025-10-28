using UnityEngine;
using UnityEngine.XR.ARFoundation;
using System.Collections.Generic;

public class FaceMaskController : MonoBehaviour
{
    [Header("AR Face Manager Reference")]
    public ARFaceManager arFaceManager;

    [Header("Mask Materials")]
    public Material mask1;
    public Material mask2;
    public Material mask3;

    private Material activeMask = null;

    void OnEnable()
    {
        if (arFaceManager != null)
            arFaceManager.facesChanged += HandleFacesChanged;
    }

    void OnDisable()
    {
        if (arFaceManager != null)
            arFaceManager.facesChanged -= HandleFacesChanged;
    }

    /// <summary>
    /// Called whenever the ARFaceManager detects faces added, updated, or removed
    /// </summary>
    private void HandleFacesChanged(ARFacesChangedEventArgs eventArgs)
    {
        foreach (ARFace face in eventArgs.added)
        {
            if (activeMask != null)
                ApplyMaskToFace(face, activeMask);
        }
    }

    /// <summary>
    /// Public method to set a mask via UI button
    /// </summary>
    public void UseMask1() => SetActiveMask(mask1);
    public void UseMask2() => SetActiveMask(mask2);
    public void UseMask3() => SetActiveMask(mask3);

    /// <summary>
    /// Remove the mask
    /// </summary>
    public void RemoveMask()
    {
        activeMask = null;
        foreach (ARFace face in arFaceManager.trackables)
        {
            ResetFaceMaterial(face);
        }
    }

    /// <summary>
    /// Set a new mask and apply to all existing faces
    /// </summary>
    private void SetActiveMask(Material mask)
    {
        activeMask = mask;
        foreach (ARFace face in arFaceManager.trackables)
        {
            ApplyMaskToFace(face, mask);
        }
    }

    /// <summary>
    /// Apply a material to a face's mesh renderer
    /// </summary>
    private void ApplyMaskToFace(ARFace face, Material mask)
    {
        MeshRenderer renderer = face.GetComponent<MeshRenderer>();
        if (renderer != null)
            renderer.material = mask;
    }

    /// <summary>
    /// Reset face material to the prefab's default
    /// </summary>
    private void ResetFaceMaterial(ARFace face)
    {
        if (arFaceManager.facePrefab != null)
        {
            MeshRenderer prefabRenderer = arFaceManager.facePrefab.GetComponent<MeshRenderer>();
            if (prefabRenderer != null)
            {
                MeshRenderer faceRenderer = face.GetComponent<MeshRenderer>();
                if (faceRenderer != null)
                    faceRenderer.material = prefabRenderer.sharedMaterial;
            }
        }
    }
}
