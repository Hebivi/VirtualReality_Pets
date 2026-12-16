using UnityEngine;

public class BallRespawn : MonoBehaviour
{
    [SerializeField] private float minHeight = -2f;
    [SerializeField] private float maxDistance = 15f;

    private Vector3 _startPosition;
    private Rigidbody _rb;

    private void Awake()
    {
        _startPosition = transform.position;
        _rb = GetComponent<Rigidbody>();
    }

    private void Update()
    {
        if (transform.position.y < minHeight || Vector3.Distance(_startPosition, transform.position) > maxDistance)
        {
            ResetBall();
        }
    }

    public void ResetBall()
    {
        if (_rb != null)
        {
            _rb.linearVelocity = Vector3.zero;
            _rb.angularVelocity = Vector3.zero;
        }
        transform.position = _startPosition;
    }
}