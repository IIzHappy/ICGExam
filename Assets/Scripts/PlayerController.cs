using UnityEngine;

public class PlayerController : MonoBehaviour
{
    public Rigidbody _rb;
    int _moveDir = 0;
    public float _moveSpeed = 8f;
    public float _jumpForce = 8f;
    bool _lookLeft = false;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        _rb = GetComponent<Rigidbody>();
    }

    // Update is called once per frame
    void Update()
    {
        _moveDir = 0;
        if (Input.GetKeyDown(KeyCode.A))
        {
            _moveDir--;
        }
        if (Input.GetKeyDown(KeyCode.D))
        {
            _moveDir++;
        }

        if (_moveDir < 0) _lookLeft = true;
        else if (_moveDir > 0) _lookLeft = false;

        _rb.AddForce(Vector3.right * _moveDir * _moveSpeed);

        if (Input.GetKeyDown(KeyCode.W))
        {
            _rb.AddForce(Vector3.up * _jumpForce, ForceMode.Impulse);
        }
        if (Input.GetKeyDown(KeyCode.S) || Input.GetKeyDown(KeyCode.Mouse0))
        {
            //shoot
        }
    }
}
