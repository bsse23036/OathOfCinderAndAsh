using UnityEngine;

public class ParallaxLayer : MonoBehaviour
{
    [SerializeField] private Transform cam;
    [Range(0f, 1f)]
    [SerializeField] private float parallaxFactor = 0.2f;

    private Vector3 startPos;
    private Vector3 camStartPos;

    private void Start()
    {
        if (cam == null && Camera.main != null)
            cam = Camera.main.transform;

        startPos = transform.position;
        if (cam != null)
            camStartPos = cam.position;
    }

    private void LateUpdate()
    {
        if (cam == null) return;

        float distX = (cam.position.x - camStartPos.x) * parallaxFactor;
        float distY = (cam.position.y - camStartPos.y) * (parallaxFactor * 0.5f);
        transform.position = new Vector3(startPos.x + distX, startPos.y + distY, startPos.z);
    }
}