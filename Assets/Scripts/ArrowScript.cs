using UnityEngine;

public class ArrowScript : MonoBehaviour
{
    private Transform target;
    public MeshRenderer meshRenderer;

    void Start()
    {
        meshRenderer = GetComponent<MeshRenderer>();
        meshRenderer.enabled = false;
    }

    public void SetTarget(Transform target)
    {
        this.target = target;
    }

    public void SetVisible()
    {
        meshRenderer.enabled = true;
    }

    public void SetInvisible()
    {
        meshRenderer.enabled = false;
    }

    public void UpdateArrow(Vector3 initialMousePosition, Vector3 currentMousePosition)
    {
        if (target != null)
        {
            Vector3 direction = initialMousePosition - currentMousePosition;
            direction.z = 0;
            transform.position = target.position;
            
            // Adjust the rotation by 90 degrees counterclockwise
            Quaternion rotation = Quaternion.LookRotation(Vector3.forward, direction);
            rotation *= Quaternion.Euler(0, 0, 90);
            transform.rotation = rotation;

            float scale = direction.magnitude / 500f;
            transform.localScale = new Vector3(scale, scale, scale);
        }
    }
}