using System;
using System.Collections.Generic;
using UnityEngine;

public class ShapesListView : MonoBehaviour
{
    public event Action<ShapeItemView, bool> ItemVisibleChanged;
    public event Action<ShapeItemView, bool> ItemSelectionChanged;

    [SerializeField] private ShapeItemView itemPrefab;
    [SerializeField] private Transform content;


    private List<ShapeItemView> _items = new();
    public List<ShapeItemView> Items => _items;

    public void Build(IReadOnlyList<Shape> shapes)
    {
        _items = new List<ShapeItemView>(shapes.Count);
        foreach (Transform child in content)
            Destroy(child.gameObject);

        foreach (Shape shape in shapes)
        {
            ShapeItemView item = Instantiate(itemPrefab, content);
            item.SetTitle(shape.gameObject.name);
            _items.Add(item);

            item.VisibleClicked += Item_VisibleClicked;
            item.SelectionCliked += Item_SelectionCliked;
        }
    }

    private void OnDestroy()
    {
        foreach (var item in _items)
        {
            item.VisibleClicked -= Item_VisibleClicked;
            item.SelectionCliked -= Item_SelectionCliked;
        }
    }

    private void Item_SelectionCliked(ShapeItemView view, bool isSelected)
    {
        ItemSelectionChanged?.Invoke(view, isSelected);
    }

    private void Item_VisibleClicked(ShapeItemView view, bool isVisible)
    {
        ItemVisibleChanged?.Invoke(view, isVisible);
    }
}
