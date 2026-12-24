using System;
using System.Collections.Generic;
using UnityEngine;

[Serializable]
public class Skin
{
    public string name;
    public int cost;
    public GameObject modelPrefab;
    public bool isOwned = false;
}
