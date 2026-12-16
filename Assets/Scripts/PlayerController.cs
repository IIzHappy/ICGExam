using UnityEngine;

public class PlayerController : MonoBehaviour
{
    public Rigidbody _rb;
    int _moveDir = 0;
    public float _moveSpeed = 8f;
    public float _jumpForce = 8f;

    bool _lookLeft = false;
    public Vector3 _spawnHeight = new Vector3(0, 0.8f, 0);
    public GameObject _slash;
    public GameObject _rocket;
    public float _rocketTime = 1;
    float _holdTimer = 0;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        _rb = GetComponent<Rigidbody>();
    }

    // Update is called once per frame
    void Update()
    {
        _moveDir = 0;
        if (Input.GetKey(KeyCode.A))
        {
            _moveDir--;
        }
        if (Input.GetKey(KeyCode.D))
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
        if (Input.GetKey(KeyCode.S) || Input.GetKey(KeyCode.Mouse0)) _holdTimer += Time.deltaTime;
        else if (Input.GetKeyUp(KeyCode.S) || Input.GetKeyUp(KeyCode.Mouse0))
        {
            Debug.Log(_holdTimer);
            if (_holdTimer >= _rocketTime) Attack(_rocket);
            else Attack(_slash);
            _holdTimer = 0;
        }
    }
    
    void Attack(GameObject attack)
    {
        if (_lookLeft) Instantiate(attack, transform.position, Quaternion.identity);
        else Instantiate(attack, transform.position, new Quaternion(0, 180, 0, 0));
    }
}
