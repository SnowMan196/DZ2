using UnityEngine;

public class ObjectRotation : MonoBehaviour
{
    [SerializeField] private float speed = 50f;     // скорость
    [SerializeField] private bool clockwise = true; // направление

    private void Update()
    {
        var direction = clockwise ? -1f : 1f;
        transform.Rotate(Vector3.up * speed * direction * Time.deltaTime);
    }
}