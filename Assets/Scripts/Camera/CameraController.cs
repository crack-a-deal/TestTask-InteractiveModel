using UnityEngine;

public class CameraController : MonoBehaviour
{
    [Header("Settings")]
    [SerializeField] private float rotateSpeed = 3f;
    [SerializeField] private float panSpeed = 0.02f;
    [SerializeField] private float zoomSpeed = 10f;
    [SerializeField] private float minDistance = 2f;
    [SerializeField] private float maxDistance = 50f;

    [Space]
    [SerializeField] private ObjectSelector objectSelector;

    private Transform target;
    private float distance;

    private void Awake()
    {
        objectSelector.ObjectSelected += OnObjectSelected;
    }

    private void OnDestroy()
    {
        objectSelector.ObjectSelected -= OnObjectSelected;
    }

    private void OnObjectSelected(Shape objectView)
    {
        target = objectView.transform;
        distance = Vector3.Distance(transform.position, target.position);
    }

    public void Rotate(Vector2 delta)
    {
        if (delta == Vector2.zero)
            return;

        if (target != null)
        {
            transform.RotateAround(target.position, Vector3.up, delta.x * rotateSpeed);
            transform.RotateAround(target.position, transform.right, -delta.y * rotateSpeed);

            transform.LookAt(target);

            distance = Vector3.Distance(transform.position, target.position);
        }
        else
        {
            transform.Rotate(Vector3.up, delta.x * rotateSpeed, Space.World);
            transform.Rotate(Vector3.right, -delta.y * rotateSpeed, Space.Self);
        }
    }

    public void Pan(Vector2 delta)
    {
        if (delta == Vector2.zero)
            return;

        Vector3 move =
            (-transform.right * delta.x - transform.up * delta.y) * panSpeed;

        transform.position += move;
    }

    public void Zoom(float scroll)
    {
        if (Mathf.Abs(scroll) < 0.001f)
            return;

        if (target != null)
        {
            distance -= scroll * zoomSpeed;
            distance = Mathf.Clamp(distance, minDistance, maxDistance);

            Vector3 direction = (transform.position - target.position).normalized;
            transform.position = target.position + direction * distance;

            transform.LookAt(target);
        }
        else
        {
            transform.position += transform.forward * scroll * zoomSpeed;
        }
    }

    public void Focus()
    {
        if (target == null)
            return;

        distance = Vector3.Distance(transform.position, target.position);
        transform.LookAt(target);
    }
}
