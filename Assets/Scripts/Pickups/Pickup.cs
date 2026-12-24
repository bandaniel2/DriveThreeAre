using UnityEngine;
using System;

public abstract class Pickup : MonoBehaviour
{
    [SerializeField] private ParticleSystem particles;
    [SerializeField] public AudioClip pickupSound;

    [SerializeField] private float rotationSpeed = 200f;
    [SerializeField] private float moveDist = 0.5f;
    [SerializeField] private float moveSpeed = 5f;

    private Vector3 startPosition;

    public static event Action<Pickup> PickupEvent;

    public float currentDistance = 0f;
    public float currentSpacing;
    public abstract float SpacingGap { get; }
    public abstract float StartSpacing { get; }


    protected virtual void Awake()
    {
        startPosition = transform.localPosition;
    }

    void Update()
    {
        transform.Rotate(Vector3.up, rotationSpeed * Time.deltaTime, Space.Self);
        float newY = startPosition.y + (Mathf.Sin(Time.time * moveSpeed) * moveDist);
        transform.localPosition = new Vector3(startPosition.x, newY, startPosition.z);
    }

    private void OnTriggerEnter(Collider other)
    {
        PickupEvent?.Invoke(this);
        Instantiate(particles, transform.position, Quaternion.identity); 
        Destroy(gameObject);
    }

    public abstract void ApplyEffect(PickupRouter router);
}
