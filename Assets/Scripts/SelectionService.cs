using System;
using System.Collections.Generic;

public class SelectionService
{
    public event Action SelectionChanged;
    private List<Shape> _selected;

    public IReadOnlyCollection<Shape> Selected => _selected;

    public SelectionService()
    {
        _selected = new List<Shape>();
    }

    public void SetSelected(Shape objectView, bool selected)
    {
        if (selected)
        {
            _selected.Add(objectView);
        }
        else
        {
            _selected.Remove(objectView);
        }
        SelectionChanged?.Invoke();

    }

    public void SelectAll(IReadOnlyList<Shape> objects)
    {
        foreach (Shape objectView in objects)
        {
            if (!IsSelected(objectView))
            {
                _selected.Add(objectView);
            }
        }

        SelectionChanged?.Invoke();
    }

    public void Clear()
    {
        if (_selected.Count == 0)
            return;

        _selected.Clear();
        SelectionChanged?.Invoke();
    }

    public bool IsSelected(Shape objectView)
    {
        return _selected.Contains(objectView);
    }
}