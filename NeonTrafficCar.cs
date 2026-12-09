using UnityEngine;

public class NeonTrafficCar : MonoBehaviour
{
    public float speed = 5f;
    void Update()
    {
        transform.Translate(Vector3.forward * speed * Time.deltaTime, Space.World);
        if (transform.position.x > 90) transform.position = new Vector3(-90, transform.position.y, transform.position.z);
    }
}
