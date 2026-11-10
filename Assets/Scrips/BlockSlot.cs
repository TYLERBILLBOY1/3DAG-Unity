using UnityEngine;

public class BlockSlot : MonoBehaviour
{
    public bool isVisible = false;
    public bool isOccupied = false;
    private MeshRenderer meshRenderer;

    private void Awake()
    {
        meshRenderer = GetComponentInChildren<MeshRenderer>();
        if (meshRenderer != null)
        {
            meshRenderer.enabled = isVisible;
        }
    }

    private void Update()
    {
        if (meshRenderer != null)
        {
            meshRenderer.enabled = isVisible;
        }
    }

    public void Visibile()
    {
        isVisible = true;
    }

    public void Invisible()
    {
        isVisible = false;
    }
}
