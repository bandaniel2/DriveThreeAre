using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;
using TMPro;
using System;

public class SkinUI : MonoBehaviour
{
    [SerializeField] private string skinName;

    [SerializeField] private Button selectButton;
    [SerializeField] private Button buyEquipButton;
    [SerializeField] private TextMeshProUGUI buyEquipText;

    public static event Action<string> SkinSelected;

    private void OnEnable()
    {
        SkinManager.SkinChanged += RefreshUI;
        MoneyManager.MoneyChanged += OnMoneyChanged;
    }

    private void OnDisable()
    {
        SkinManager.SkinChanged -= RefreshUI;
        MoneyManager.MoneyChanged -= OnMoneyChanged;
    }

    private void Start()
    {
        buyEquipButton.onClick.AddListener(BuyOrEquipSkin);
        selectButton.onClick.AddListener(SelectSkin);
        RefreshUI();
    }

    public void SelectSkin()
    {
        SkinSelected?.Invoke(skinName);
    }

    private void BuyOrEquipSkin()
    {
        if (SkinManager.Instance.IsOwned(skinName))
        {
            SkinManager.Instance.EquipSkin(skinName);
        }
        else
        {
            SkinManager.Instance.BuySkin(skinName);
        }

        RefreshUI();
    }

    private void OnMoneyChanged(int _)
    {
        RefreshUI();
    }

    public void RefreshUI()
    {
        Skin skin = SkinManager.Instance.GetSkin(skinName);

        if (skin.isOwned)
        {
            buyEquipText.text = "Equip";
            buyEquipButton.interactable = SkinManager.Instance.CurrentSkin != skin;
        }
        else
        {
            buyEquipText.text = $"Buy ({skin.cost}$)";
            buyEquipButton.interactable =
                MoneyManager.Instance.currentMoney >= skin.cost;
        }
    }
}
