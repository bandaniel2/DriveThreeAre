using UnityEngine;

public class SkinPreview : MonoBehaviour
{
    [SerializeField] private GameObject currentModel;

    void Start()
    {
        //location = currentModel.transform.position;
        //rotation = currentModel.transform.rotation;
    }

    public void PreviewSkin(string skinName)
    {
        Skin skin = SkinManager.Instance.GetSkin(skinName);

        Destroy(currentModel);

        currentModel = Instantiate(
            skin.modelPrefab,
            gameObject.transform
        );
    }

    private void OnEnable()
    {
        SkinUI.SkinSelected += PreviewSkin;
    }

    private void OnDisable()
    {
        SkinUI.SkinSelected -= PreviewSkin;
    }
}