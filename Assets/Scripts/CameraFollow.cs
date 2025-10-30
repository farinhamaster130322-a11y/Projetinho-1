using UnityEngine;

public class CameraFollow : MonoBehaviour
{
    public Transform target;        // Referência ao jogador
    public float smoothSpeed = 0.12f;  // Suavidade do movimento
    public Vector3 offset = new Vector3(0, 0, -10);         // Offset da câmera em relação ao jogador

    void LateUpdate()
    {
        if (target == null) return;

        Vector3 desiredPosition = target.position + offset;
        Vector3 smoothedPosition = Vector3.Lerp(transform.position, desiredPosition, smoothSpeed);
        transform.position = smoothedPosition;
    }
}
