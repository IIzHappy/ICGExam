using UnityEngine;

public class RocketController : MonoBehaviour
{
    public static float _lifeSpan = 5f;
    float _timer = 0;

    public Rigidbody _rb;
    public static float _speed = 12f;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        _rb = GetComponent<Rigidbody>();
        _rb.AddForce(Vector3.right * _speed, ForceMode.Impulse);
    }

    // Update is called once per frame
    void Update()
    {
        _timer += Time.deltaTime;
        if (_timer > _lifeSpan)
        {
            Destroy(gameObject);
            return;
        }
    }
}
