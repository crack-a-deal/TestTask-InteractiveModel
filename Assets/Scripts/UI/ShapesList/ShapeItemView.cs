using System;
using TMPro;
using UnityEngine;

public class ShapeItemView : MonoBehaviour
{
    public event Action<ShapeItemView, bool> SelectionCliked;
    public event Action<ShapeItemView, bool> VisibleClicked;

    [SerializeField] private TMP_Text title;
    [SerializeField] private ToggleView selectionToggle;
    [SerializeField] private ToggleView visibleToggle;
    [SerializeField] private UnityEngine.UI.Outline outline;


    private void Awake()
    {
        selectionToggle.Changed += SelectionToggle_IsOn;
        visibleToggle.Changed += VisibleToggle_IsOn;
    }

    private void OnDestroy()
    {
        selectionToggle.Changed -= SelectionToggle_IsOn;
        visibleToggle.Changed -= VisibleToggle_IsOn;
    }

    public void SetTitle(string figureTitle)
    {
        title.text = figureTitle;
    }

    public void SetOutline(bool isSelected)
    {
        outline.enabled = isSelected;
    }

    public void SetSelectionToggle(bool isSelected)
    {
        selectionToggle.SetValueWithoutNotify(isSelected);
    }
    public void SetVisibleToggle(bool isVisible)
    {
        visibleToggle.SetValueWithoutNotify(isVisible);
    }

    private void SelectionToggle_IsOn(bool isSelected)
    {
        SelectionCliked?.Invoke(this, isSelected);
    }

    private void VisibleToggle_IsOn(bool isVisible)
    {
        VisibleClicked?.Invoke(this, isVisible);
    }
}
