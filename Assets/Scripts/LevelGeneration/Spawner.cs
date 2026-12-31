using UnityEngine;
using Unity.Mathematics;
using UnityEngine.Splines;
using System.Collections.Generic;

public class Spawner : MonoBehaviour
{
    [SerializeField] public SplineContainer splineContainer;

    [SerializeField] private List<Pickup> pickups;
    [SerializeField] private List<MoneyPickup> moneyPickups;

    [SerializeField] public float roadWidth = 12f;
    [SerializeField] public float heightOffset = 1.5f;

    private List<GameObject> activePickups = new List<GameObject>();

    private float maxOffset;
    [HideInInspector] public int iteration;
    private Spline spline;

    public void Init()
    {
        foreach(Pickup pickup in pickups)
        {
            pickup.currentDistance = 0;
            pickup.currentSpacing = pickup.StartSpacing;
        }
        foreach(MoneyPickup money in moneyPickups)
        {
            money.currentDistance = 0;
            money.currentSpacing = money.StartSpacing;
        }
        maxOffset = roadWidth / 2f;
        spline = splineContainer.Spline;
    }

    public void GeneratePickups()
    {
        float totalLength = 0f;

        for (int i = 0; i < spline.Count - 2; i++)
        {
            BezierCurve curve = spline.GetCurve(i);
            totalLength += CurveUtility.CalculateLength(curve);
        }

 
        foreach (Pickup pickup in pickups)
        {
            SpawnPickup(pickup, totalLength);
        }
        foreach (MoneyPickup money in moneyPickups)
        {
            if(money.startSpawn > iteration)
            {
                updateSpacing(money, totalLength);
            }
            else if(money.currentSpacing < money.endSpacing && money.peak + 5 > iteration)
            {
                SpawnMoney(money, totalLength);
            }
        }
        iteration++;
    }

    private void SpawnPickup(Pickup pickup, float totalLength)
    {
        PlacePickup(pickup,totalLength);

        pickup.currentSpacing += pickup.SpacingGap;

        if(pickup.currentSpacing <= 1)
        {
            pickup.currentSpacing = 1;
        }
    }

    private void SpawnMoney(MoneyPickup money, float totalLength)
    {
        PlacePickup(money,totalLength);

        if(iteration < money.peak)
        {
            money.currentSpacing += money.SpacingGap;

            if(money.currentSpacing <= 1)
            {
                money.currentSpacing = 1;
            }
        }
        else
        {
            money.currentSpacing -= money.SpacingGap * 4;
        }
        
    }

    private void PlacePickup(Pickup pickup, float totalLength)
    {
        while (pickup.currentDistance + pickup.currentSpacing <= totalLength)
        {
            pickup.currentDistance += pickup.currentSpacing * UnityEngine.Random.Range(0.8f, 1.3f);
        
            float t = spline.ConvertIndexUnit(pickup.currentDistance, PathIndexUnit.Distance, PathIndexUnit.Normalized);

            Vector3 position = splineContainer.EvaluatePosition(t);
            Vector3 tangent = splineContainer.EvaluateTangent(t);
            Vector3 right = Vector3.Cross(tangent, Vector3.up).normalized;

            float lateralOffset = UnityEngine.Random.Range(-maxOffset, maxOffset);
            Vector3 spawnPosition = position + right * lateralOffset + Vector3.up * heightOffset;

            GameObject SpawnedPickup = Instantiate(pickup.gameObject, spawnPosition, Quaternion.identity);
            activePickups.Add(SpawnedPickup);
        }
    }


    private void updateSpacing(Pickup pickup, float totalLength)
    {
        while (pickup.currentDistance + pickup.currentSpacing <= totalLength)
        {
            pickup.currentDistance += pickup.currentSpacing;
        }
    }

    public void CleanupPickups(float cutoff)
    {
        for (int i = activePickups.Count - 1; i >= 0; i--)
        {
            if (activePickups[i] == null)
            {
                activePickups.RemoveAt(i);
            }
            else if (activePickups[i].transform.position.z < cutoff)
            {
                Destroy(activePickups[i]);
                activePickups.RemoveAt(i);
            }
        }
    }

    public void OnKnotsRemoved(float removedLength)
    {
        foreach (Pickup pickup in pickups)
        {
            pickup.currentDistance -= removedLength;
            pickup.currentDistance = Mathf.Max(0, pickup.currentDistance);
        }
        foreach (MoneyPickup money in moneyPickups)
        {
            money.currentDistance -= removedLength;
            money.currentDistance = Mathf.Max(0, money.currentDistance);
        }
    }
}
