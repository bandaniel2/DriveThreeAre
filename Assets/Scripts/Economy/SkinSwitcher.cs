using UnityEngine;

public class SkinSwitcher : MonoBehaviour
{
    [SerializeField] private Transform player;
    [SerializeField] private GameObject currentModel;

    private Vector3 position;
    private Quaternion rotation;
    private Vector3 scale;

    void Start()
    {
        position = currentModel.transform.localPosition;
        rotation = currentModel.transform.localRotation;
        scale = currentModel.transform.localScale;

        ApplySkin();
    }

    public void ApplySkin()
    {
        Skin skin = SkinManager.Instance.CurrentSkin;

        Destroy(currentModel);

        currentModel = Instantiate(
            skin.modelPrefab,
            player
        );

        currentModel.transform.localPosition = position;
        currentModel.transform.localRotation = rotation;
        currentModel.transform.localScale = scale;
    }
}
