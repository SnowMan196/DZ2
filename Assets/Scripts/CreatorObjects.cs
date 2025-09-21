using UnityEngine;

public class CreatorObjects : MonoBehaviour
{
    [SerializeField] private Transform center;       // центр (стул)
    [SerializeField] private GameObject objectPrefab; // префаб (Вергиль)
    [SerializeField] private int objectCount = 5;     // сколько Вергилиев
    [SerializeField] private float radius = 5f;       // радиус круга
    [SerializeField] private float speed = 50f;       // скорость вращения
    [SerializeField] private bool clockwise = true;   // направление

    private Transform[] objects;
    private float angle;

    private void Awake()
    {
        objects = new Transform[objectCount];
        var deltaAngle = 360f / objectCount;

        for (var i = 0; i < objectCount; i++)
        {
            var angleRad = i * deltaAngle * Mathf.Deg2Rad;
            var pos = new Vector3(Mathf.Cos(angleRad) * radius, 0f, Mathf.Sin(angleRad) * radius);

            var newObj = Instantiate(objectPrefab, center.position + pos, Quaternion.identity);
            objects[i] = newObj.transform;
        }
    }

    private void Update()
    {
        var direction = clockwise ? -1f : 1f;
        angle += speed * direction * Time.deltaTime;

        var deltaAngle = 360f / objectCount;

        for (var i = 0; i < objects.Length; i++)
        {
            var current = angle + i * deltaAngle;
            var rad = current * Mathf.Deg2Rad;
            var pos = new Vector3(Mathf.Cos(rad) * radius, 0f, Mathf.Sin(rad) * radius);

            objects[i].position = center.position + pos;
        }
    }
}