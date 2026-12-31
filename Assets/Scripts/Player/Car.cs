using System;
using UnityEngine;

public class Car : MonoBehaviour
{
    [HideInInspector] public float acceleration;
    [HideInInspector] public float brakes;
    [HideInInspector] public float topSpeed;
    [SerializeField] private float defaultDecceleration = 10f;
    [SerializeField] private float turnSpeed;
    [SerializeField] private float speedToHalveTurning = 35f;
    [SerializeField] private float minTurnMultiplier = 0.1f;
    [SerializeField] private float fallThreshold = -2f;

    public static event Action CarFell;
    public static event Action<float> SpeedChanged;
    public static event Action<float> DistanceChanged;

    private Rigidbody rb;
    private CarAudio carAudio;

    private float turnInput;
    private float moveInput = 0;
    
    [SerializeField] private float currentSpeed;
    public float CurrentSpeed => currentSpeed;


    void Awake()
    {
        rb = GetComponent<Rigidbody>();
        carAudio = GetComponent<CarAudio>();
        rb.constraints = RigidbodyConstraints.FreezeRotationX | RigidbodyConstraints.FreezeRotationZ;

        rb.interpolation = RigidbodyInterpolation.Interpolate;

        turnSpeed = OptionsManager.Instance.turnSpeed;
        currentSpeed = 0;
    }

    void FixedUpdate()
    {
        Move();
        Turn();
        CheckFall();
        carAudio.PlayCarSound(moveInput);
    }

    public void Input(float turn, float move)
    {
        turnInput = turn;
        moveInput = move;
    }

    public void Respawn(Vector3 position, Quaternion rotation)
    {
        rb.linearVelocity = Vector3.zero;
        rb.angularVelocity = Vector3.zero;
        currentSpeed = 0f;
        Input(0f, 0f);

        rb.position = position;
        rb.rotation = rotation;
        transform.SetPositionAndRotation(position, rotation);
    }

    private void Move()
    {
        if (Mathf.Abs(moveInput) > 0.01f)
        {
            float speedFactor = 1;
            if ((moveInput * currentSpeed) > 0)
            {
                speedFactor += Mathf.Abs(currentSpeed) * 0.1f;
            }
            float speedMultiplier = moveInput > 0? acceleration : brakes;

            currentSpeed += moveInput * speedMultiplier / speedFactor * Time.fixedDeltaTime;
            currentSpeed = Mathf.Min(currentSpeed,topSpeed);
        }
        else
        {
            currentSpeed = Mathf.MoveTowards(currentSpeed, 0f, defaultDecceleration * Time.fixedDeltaTime);
        }

        SpeedChanged?.Invoke(currentSpeed);
        DistanceChanged?.Invoke(transform.position.z);

        Vector3 playerVelocity = -transform.right * currentSpeed;
        playerVelocity.y = rb.linearVelocity.y;
        rb.linearVelocity = playerVelocity;
    }

    private void Turn()
    {
        if (Mathf.Abs(currentSpeed) > 0.01f && Mathf.Abs(turnInput) > 0.01f)
        {
            float speedMultiplier = 1f / (1f + (Mathf.Abs(currentSpeed) / speedToHalveTurning));
            speedMultiplier = Mathf.Max(speedMultiplier, minTurnMultiplier);
            float turnAmount = turnInput * turnSpeed * Time.fixedDeltaTime * speedMultiplier;
            Quaternion turnRotation = Quaternion.Euler(0f, turnAmount, 0f);
            rb.MoveRotation(rb.rotation * turnRotation);
        }
        else
        {
            rb.angularVelocity *= 0.5f;
        }
    }

    private void CheckFall()
    {
        if (transform.position.y < fallThreshold)
        {
            CarFell?.Invoke();
        }
    }
    
    public Vector3 GetLinearVelocity()
    {
        return rb.linearVelocity;
    }
}
