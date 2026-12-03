using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SwapMaterial : MonoBehaviour
{
    // Materials that can be swapped
    public Material defaultMaterial;  // Assign the default material in the Inspector
    public Material newMaterial;      // Assign the new material in the Inspector

    // Renderer of the object this script is attached to
    private Renderer objectRenderer;

    void Start()
    {
        // Get the renderer component
        objectRenderer = GetComponent<Renderer>();

        // Set the object to use the default material initially
        if (objectRenderer != null && defaultMaterial != null)
        {
            objectRenderer.material = defaultMaterial;
        }
    }

    // Function to swap to the default material
    public void SwapToDefaultMaterial()
    {
        if (objectRenderer != null && defaultMaterial != null)
        {
            objectRenderer.material = defaultMaterial;
        }
    }

    // Function to swap to the new material
    public void SwapToNewMaterial()
    {
        if (objectRenderer != null && newMaterial != null)
        {
            objectRenderer.material = newMaterial;
        }
    }
}
