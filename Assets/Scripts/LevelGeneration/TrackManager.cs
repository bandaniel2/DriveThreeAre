using UnityEngine;
using System.Collections.Generic;

public class TrackManager : MonoBehaviour
{
    [SerializeField] private int knotCount = 6;
    [SerializeField] private int knotBuffer = 4;

    private List<float> knotCoordinates;
    private int currentCheckpoint = 0;

    [SerializeField] private Car car;

    private Spawner spawner;
    private TrackGenerator trackGenerator;

    public void Init()
    {
        knotCoordinates = new List<float>();

        spawner = GetComponent<Spawner>();
        spawner.Init();
        trackGenerator = GetComponent<TrackGenerator>();
        trackGenerator.Init();

        knotCoordinates.AddRange(trackGenerator.GenerateTrack(knotCount));
        spawner.GeneratePickups();

        RespawnPlayer();
    }

    private void OnEnable()
    {
        Car.CarFell += RespawnPlayer;
    }

    private void OnDisable()
    {
        Car.CarFell -= RespawnPlayer;
    }

    public void UpdateTrack(float playerPosition)
    {
        if (playerPosition >= knotCoordinates[currentCheckpoint + 1])
        {
            currentCheckpoint++;

            if (currentCheckpoint >= knotCoordinates.Count - knotBuffer)
            {
                GenerateNextChunk();
            }
        }
    }

    private void GenerateNextChunk()
    {
        knotCoordinates.AddRange(trackGenerator.GenerateTrack(knotCount));
        spawner.GeneratePickups();

        int knotsToRemove = currentCheckpoint - knotBuffer;

        if (knotsToRemove > 0)
        {
            float cutoff = knotCoordinates[knotsToRemove - 1];

            float removedLength = trackGenerator.RemoveTrack(knotsToRemove);

            spawner.OnKnotsRemoved(removedLength);
            spawner.CleanupPickups(cutoff);

            knotCoordinates.RemoveRange(0, knotsToRemove);
            currentCheckpoint -= knotsToRemove;
        }
    }

    private void RespawnPlayer()
    {
        var (spawnPos, spawnRot) = trackGenerator.GetKnotPosition(currentCheckpoint);
        car.Respawn(spawnPos, spawnRot);
    }

}
