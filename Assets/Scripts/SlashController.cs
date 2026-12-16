using UnityEngine;

public class SlashController : MonoBehaviour
{
    public static float _lifeSpan = 0.1f;
    float _timer = 0;

    public Material _mat;
    void Start()
    {
        if (_mat == null) _mat = GetComponent<Material>();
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
        _mat.SetFloat("_SlashBlend", Mathf.Lerp(.8f, .2f, _timer / _lifeSpan));
    }
}
