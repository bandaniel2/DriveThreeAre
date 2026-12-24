using System;
using UnityEngine;
using UnityEngine.Splines;
using System.Collections.Generic;

public class TrackGenerator : MonoBehaviour
{
    public SplineContainer splineContainer;
    private Spline spline;

    public int minSegmentLength = 30;
    public int maxSegmentLength = 200;
    public int minTurnDegrees = 10;
    public int maxTurnDegrees = 100;

    private System.Random random;
    private int direction = Forward;

    private const int MinDirection = 1;
    private const int MaxDirection = 179;
    private const int Forward = 90;

    public void Init()
    {
        random = new System.Random();
        spline = splineContainer.Spline;
    }

    public List<float> GenerateTrack(int knotCount)
    {
        List<float> newKnots = new List<float>();
        Vector3 position = Vector3.zero;

        if (spline.Count > 0)
        {
            position = (Vector3)spline[^1].Position;
        }
        else
        {
            spline.Add(position, TangentMode.AutoSmooth);
            newKnots.Add(position.z);
            knotCount--;
        }

        for (int i = 0; i < knotCount; i++)
        {
            direction = GenerateRandomDirection(direction);
            int distance = random.Next(minSegmentLength, maxSegmentLength);

            position += CalculateOffset(direction, distance);

            spline.Add(position, TangentMode.AutoSmooth);
            newKnots.Add(position.z);
        }

        return newKnots;
    }

    public float RemoveTrack(int knotCount)
    {
        float removedLength = 0f;

        for (int i = 0; i < knotCount; i++)
        {
            removedLength += spline.GetCurveLength(0);
            spline.RemoveAt(0);
        }

        return removedLength;
    }

    private int GenerateRandomDirection(int previousDirection)
    {
        int lowerBound = Math.Max(MinDirection, previousDirection - maxTurnDegrees);
        int upperBound = Math.Min(MaxDirection, previousDirection + maxTurnDegrees);

        int newDirection = random.Next(lowerBound, upperBound - 2 * minTurnDegrees);

        if (Math.Abs(newDirection - previousDirection) < minTurnDegrees)
        {
            newDirection += 2 * minTurnDegrees;
        }

        return newDirection;
    }

    private Vector3 CalculateOffset(int direction, int distance)
    {
        float angleInRadians = direction * Mathf.Deg2Rad;

        return new Vector3(distance * Mathf.Cos(angleInRadians), 0f, distance * Mathf.Sin(angleInRadians));
    }

    public (Vector3 position, Quaternion rotation) GetKnotPosition(int knotIndex)
    {
        if (spline == null || knotIndex < 0 || knotIndex >= spline.Count)
            return (Vector3.zero, Quaternion.identity);

        Vector3 position = splineContainer.transform.TransformPoint((Vector3)spline[knotIndex].Position);
        Vector3 nextPosition = splineContainer.transform.TransformPoint((Vector3)spline[knotIndex + 1].Position);

        Vector3 trackDirection = (nextPosition - position).normalized;

        trackDirection.y = 0f;

        Quaternion rotation = Quaternion.FromToRotation(-Vector3.right, trackDirection);

        return (position, rotation);
    }
}
