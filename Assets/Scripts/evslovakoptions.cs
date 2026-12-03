using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class evslovakoptions : MonoBehaviour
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
                explanationText.text = "Nočné nabíjanie presúva spotrebu energie mimo obdobia špičkového dopytu, čím podporuje vyváženejšiu a efektívnejšiu prevádzku systému.";
                break;
            case 1:
                explanationText.text = "Nabíjanie na poludnie pridáva vysoké elektrické zaťaženie počas už aj tak vyťaženého obdobia, čím zvyšuje tlak na energetický systém.";
                break;
            case 2:
                explanationText.text = "Nabíjanie v neskorých večerných hodinách sa začína po období špičkového dopytu, čím pomáha znižovať zaťaženie systému a zlepšovať jeho celkovú efektívnosť.";
                break;
        }
    }
}
