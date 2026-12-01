using UnityEngine;

// Самостійна робота: скрипт, який повільно обертає об'єкт.
public class RotateObject : MonoBehaviour
{
    [Tooltip("Швидкість обертання, градусів на секунду навколо кожної осі")]
    public Vector3 degreesPerSecond = new Vector3(0f, 30f, 0f);

    void Update()
    {
        transform.Rotate(degreesPerSecond * Time.deltaTime);
    }
}
