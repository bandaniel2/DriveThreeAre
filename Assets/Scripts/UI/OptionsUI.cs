using UnityEngine;
using TMPro;
using System;

public class OptionsUI : MonoBehaviour
{
    [SerializeField] private TMP_InputField sensitivityInputField;

    void Start()
    {
        sensitivityInputField.text = OptionsManager.Instance.turnSpeed.ToString();
        sensitivityInputField.onEndEdit.AddListener(TriggerSensitivityChanged);
    }

    private void TriggerSensitivityChanged(string value)
    {
        if (float.TryParse(value, out float parsedValue))
        {
            OptionsManager.Instance.turnSpeed = parsedValue;
        }
    }
}
