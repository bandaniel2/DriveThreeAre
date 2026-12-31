using UnityEngine;

public class SessionManager : MonoBehaviour
{
    [SerializeField] private Player player;

    private TrackManager trackManager;
    private UpgradeRouter updgradeRouter;


    void Awake()
    {
        updgradeRouter = GetComponent<UpgradeRouter>();
        updgradeRouter.ApplyUpgrades();

        trackManager = GetComponent<TrackManager>();
        trackManager.Init();
    }

    void Update()
    {
        if(player != null)
        {
            trackManager.UpdateTrack(player.transform.position.z);
        }
    }
}
