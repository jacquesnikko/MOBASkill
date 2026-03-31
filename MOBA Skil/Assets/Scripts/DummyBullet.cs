using UnityEngine;

public class DummyBullet : MonoBehaviour
{
    public float speed = 10f;

    void Update()
    {
        // Fly forward continuously
        transform.Translate(Vector3.forward * speed * Time.deltaTime);
    }

    void Start()
    {
        // Destroy after 3 seconds so they don't clutter the scene
        Destroy(gameObject, 3f); 
    }
}