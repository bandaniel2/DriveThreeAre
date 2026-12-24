using UnityEngine;
using System;
using UnityEngine.InputSystem;

public class Player : MonoBehaviour
{
    [SerializeField] private InputAction turnAction;
    [SerializeField] private InputAction moveAction;

    [SerializeField] private Camera MainCamera;
    [SerializeField] private ParticleSystem particles;

    public int lives;
    public static event Action<int> PlayerDamaged;
    public static event Action PlayerDied;

    private Car car;

    void Awake()
    {
        car = GetComponent<Car>();
    }

    void Start()
    {
        PlayerDamaged.Invoke(lives);
    }
    
    void OnEnable()
    {
        turnAction.Enable();
        moveAction.Enable();
        TimeManager.GameOver += Die;
    }

    void OnDisable()
    {
        turnAction.Disable();
        moveAction.Disable();
        TimeManager.GameOver -= Die;
    }

    void Update()
    {
        car.Input(turnAction.ReadValue<float>(), moveAction.ReadValue<float>());
    }

    public void TakeDamage()
    {
        lives--;
        if(lives <= 0)
        {
            PlayerDied?.Invoke();
        }
        else
        {
            PlayerDamaged.Invoke(lives);
        }
    } 

    public void Die(float _)
    {
        Instantiate(particles, transform.position, Quaternion.identity);
        MainCamera.transform.SetParent(null);

        Destroy(gameObject);
    }
}
