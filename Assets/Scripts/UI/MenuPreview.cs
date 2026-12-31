using UnityEngine;

public class MenuPreview : MonoBehaviour
{
    [SerializeField] private GameObject currentModel1;
    [SerializeField] private GameObject parent1;
    [SerializeField] private GameObject currentModel2;
    [SerializeField] private GameObject parent2;

    void Start()
    {
        Skin skin = SkinManager.Instance.CurrentSkin;

        Destroy(currentModel1);
        Destroy(currentModel2);

        currentModel1 = Instantiate(
            skin.modelPrefab,
            parent1.transform
        );

        currentModel2 = Instantiate(
            skin.modelPrefab,
            parent2.transform
        );
    }
}