using UnityEngine;

public class CameraManager : MonoBehaviour
{
    [SerializeField] private CameraInput input;
    [SerializeField] private CameraController controller;

    void Update()
    {
        if (input.RotatePressed)
            controller.Rotate(input.Rotation);

        if (input.PanPressed)
            controller.Pan(input.Pan);

        controller.Zoom(input.Zoom);

        if (input.FocusPressed)
            controller.Focus();
    }
}
