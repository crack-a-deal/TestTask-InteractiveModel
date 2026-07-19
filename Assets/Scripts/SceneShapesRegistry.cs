using System.Collections.Generic;
using UnityEngine;

public class SceneShapesRegistry : MonoBehaviour
{
    [SerializeField] private List<Shape> shapes;

    public IReadOnlyList<Shape> Shapes => shapes;
}
