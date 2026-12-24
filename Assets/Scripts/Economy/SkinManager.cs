using System;
using System.Collections.Generic;
using UnityEngine;

public class SkinManager : MonoBehaviour
{
    public static SkinManager Instance { get; private set; }

    [SerializeField] private List<Skin> skins;

    public Skin CurrentSkin { get; private set; }

    public static event Action SkinChanged;

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
            return;
        }

        // First skin is free and owned
        if (skins.Count > 0)
        {
            skins[0].isOwned = true;
            CurrentSkin = skins[0];
        }
    }

    public Skin GetSkin(string name)
    {
        return skins.Find(s => s.name == name);
    }

    public bool IsOwned(string name)
    {
        return GetSkin(name).isOwned;
    }

    public void BuySkin(string name)
    {
        Skin skin = GetSkin(name);

        if (MoneyManager.Instance.SpendMoney(skin.cost))
        {
            skin.isOwned = true;
        }
    }

    public void EquipSkin(string name)
    {
        Skin skin = GetSkin(name);

        CurrentSkin = skin;
        SkinChanged?.Invoke();
    }
}
