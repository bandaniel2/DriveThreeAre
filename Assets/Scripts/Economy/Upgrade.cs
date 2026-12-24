using System;
using System.Collections.Generic;
using UnityEngine;

[Serializable]
public class Upgrade
{
    public string name;

    [HideInInspector] public int currentLevel = 0;
    public List<Level> levels;
}

[Serializable]
public class Level
{
    public int cost;
    public float value;
}
