using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class OptionsHandler : MonoBehaviour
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
                explanationText.text = "Early morning operation prepares indoor comfort during a lower demand period, supporting more efficient energy use.";
                break;
            case 1:
                explanationText.text = "Midday operation increases demand during a peak period, making energy use less efficient and harder to coordinate with other systems.";
                break;
            case 2:
                explanationText.text = "Late evening operation shifts demand away from peak hours, helping balance the energy system more effectively.";
                break;
        }
    }
}
