using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class OptionsEV : MonoBehaviour
{
    public Dropdown dropdown;
    public TextMeshProUGUI explanationText;

    private void Start()
    {
        OnRoutineChanged(dropdown.value);
        dropdown.onValueChanged.AddListener(OnRoutineChanged);
    }

    public void OnRoutineChanged(int index)
    {
        switch (index)
        {
            case 0:
                explanationText.text = "Overnight charging shifts energy use away from peak demand, supporting more balanced and efficient system operation.";
                break;
            case 1:
                explanationText.text = "Midday charging adds a high electrical load during an already busy period, increasing strain on the energy system.";
                break;
            case 2:
                explanationText.text = "Late evening charging begins after peak demand, helping reduce system load and improve overall efficiency.";
                break;
        }
    }
}
