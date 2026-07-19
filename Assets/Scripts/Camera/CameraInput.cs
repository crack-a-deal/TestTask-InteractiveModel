using UnityEngine;

public class CameraInput : MonoBehaviour
{
    public Vector2 Rotation { get; private set; }
    public Vector2 Pan { get; private set; }
    public float Zoom { get; private set; }

    public bool RotatePressed => Input.GetMouseButton(1);
    public bool PanPressed => Input.GetMouseButton(0);
    public bool FocusPressed => Input.GetKeyDown(KeyCode.F);

    void Update()
    {
        Rotation = Vector2.zero;
        Pan = Vector2.zero;
        Zoom = 0;

        if (RotatePressed)
        {
            Rotation = new Vector2(
                Input.GetAxis("Mouse X"),
                Input.GetAxis("Mouse Y"));
        }

        if (PanPressed)
        {
            Pan = new Vector2(
                Input.GetAxis("Mouse X"),
                Input.GetAxis("Mouse Y"));
        }

        Zoom = Input.GetAxis("Mouse ScrollWheel");
    }
}
