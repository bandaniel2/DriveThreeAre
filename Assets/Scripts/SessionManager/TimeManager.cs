using System;
using UnityEngine;

public class TimeManager : MonoBehaviour
{
    public float timeRemaining;
    public float maxTime;
    private float score;
    private bool gameOver = false;

    [SerializeField] private float punishment;

    public static event Action<float> TimeUpdated;
    public static event Action<float> GameOver;

    void Awake()
    {
        score = 0f;
    }

    void Start()
    {
        timeRemaining = maxTime;
    }

    void Update()
    {
        if(!gameOver)
        {
            float deltaTime = Time.deltaTime;
            timeRemaining -= deltaTime;
            TimeUpdated?.Invoke(timeRemaining);
            score += deltaTime;

            if (timeRemaining <= 0f)
            {
                TriggerGameOver();
            }
        }
    }

    void OnEnable()
    {
        Player.PlayerDied += TriggerGameOver;
        Car.CarFell += DecreaseTime;
    }

    void OnDisable()
    {
        Player.PlayerDied -= TriggerGameOver;
        Car.CarFell -= DecreaseTime;
    }

    private void TriggerGameOver()
    {
        gameOver = true;
        GameOver?.Invoke(score);
    }

    public void AddTime(float seconds)
    {
        timeRemaining += seconds;
        timeRemaining = Mathf.Min(timeRemaining,maxTime);
    }

    public void DecreaseTime()
    {
        timeRemaining -= punishment;
    }
}
