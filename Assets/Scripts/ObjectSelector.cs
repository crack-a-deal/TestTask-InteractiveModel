using System;
using UnityEngine;

public class ObjectSelector : MonoBehaviour
{
    public event Action<Shape> ObjectSelected;

    private Shape _currentObject;

    private void Update()
    {
        if (!Input.GetKeyDown(KeyCode.F))
            return;

        Ray ray = Camera.main.ScreenPointToRay(Input.mousePosition);

        if (!Physics.Raycast(ray, out RaycastHit hit))
            return;

        Shape objectView = hit.collider.GetComponent<Shape>();

        if (objectView == null)
            return;

        _currentObject = objectView;
        ObjectSelected?.Invoke(_currentObject);
    }
}
