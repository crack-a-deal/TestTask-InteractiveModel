using System;
using UnityEngine;

[RequireComponent(typeof(Renderer))]
public class Shape : MonoBehaviour
{
    public event Action<float> TransparencyChanged;
    public event Action<bool> VisibleChanged;

    [SerializeField] private Outline outline;

    private Renderer _objectRenderer;
    private Material _material;

    private void Awake()
    {
        _objectRenderer = GetComponent<Renderer>();
        _material = _objectRenderer.material;
    }

    public void SetTransparency(float alpha)
    {
        Color current = _material.color;
        current.a = Mathf.Clamp01(alpha);

        _material.color = current;
        TransparencyChanged?.Invoke(alpha);
    }

    public void SetVisible(bool visible)
    {
        gameObject.SetActive(visible);
        VisibleChanged?.Invoke(visible);
    }

    public void SetOutline(bool isSelected)
    {
        outline.enabled = isSelected;
    }
}
