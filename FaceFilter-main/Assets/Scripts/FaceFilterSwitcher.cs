using UnityEngine;
using UnityEngine.XR.ARFoundation;

public class FaceFilterSwitcher : MonoBehaviour
{
    [Header("AR Face Manager")]
    public ARFaceManager faceManager;

    [Header("Filters inside the ARFace Prefab")]
    public string[] filterNames; // Names of the filters inside the prefab

    [Header("Materials and Textures")]
    public Material[] filterMaterials; // One per filter
    public Texture[] filterTextures;   // Optional mask/texture per filter

    private GameObject[] currentFilters;
    private ARFace currentFace;

    void OnEnable()
    {
        faceManager.facesChanged += OnFacesChanged;
    }

    void OnDisable()
    {
        faceManager.facesChanged -= OnFacesChanged;
    }

    void OnFacesChanged(ARFacesChangedEventArgs args)
    {
        if (args.added.Count > 0 && currentFace == null)
        {
            currentFace = args.added[0];
            InitializeFilters();
        }
    }

    void InitializeFilters()
    {
        currentFilters = new GameObject[filterNames.Length];

        for (int i = 0; i < filterNames.Length; i++)
        {
            var filter = currentFace.transform.Find(filterNames[i])?.gameObject;
            if (filter != null)
            {
                filter.SetActive(false); // deactivate all at start
                currentFilters[i] = filter;
            }
        }
    }

    /// <summary>
    /// Call this from a Button OnClick() in the Inspector
    /// </summary>
    public void ActivateFilter(int index)
    {
        if (currentFilters == null || currentFilters.Length == 0) return;

        for (int i = 0; i < currentFilters.Length; i++)
        {
            bool isActive = (i == index);
            currentFilters[i].SetActive(isActive);

            if (isActive)
            {
                var renderer = currentFilters[i].GetComponent<Renderer>();
                if (renderer != null)
                {
                    // Apply material if available
                    if (i < filterMaterials.Length && filterMaterials[i] != null)
                        renderer.material = filterMaterials[i];

                    // Apply mask/texture if available
                    if (i < filterTextures.Length && filterTextures[i] != null)
                        renderer.material.mainTexture = filterTextures[i];
                }
            }
        }
    }
}
