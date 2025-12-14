using UnityEngine;

public class movingobstacle : MonoBehaviour
{
    [SerializeField] float distanceToCover;
    [SerializeField] float Speed;

    private Vector3 startingPosition;

    void Start()
    {
        startingPosition = transform.position;
    }

    void Update()
    {
        Vector3 v = startingPosition;
        v.x += distanceToCover * Mathf.Sin(Time.time * Speed);
        transform.position = v;
    }
}
