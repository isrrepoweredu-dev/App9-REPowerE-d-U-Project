using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class OptionsSLOVAKL : MonoBehaviour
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
                explanationText.text = "Prevádzka v skorých ranných hodinách pripraví príjemné vnútorné prostredie počas obdobia nižšieho dopytu, čím podporuje efektívnejšie využívanie energie.";
                break;
            case 1:
                explanationText.text = "Prevádzka na poludnie zvyšuje dopyt počas špičky, čím sa využívanie energie stáva menej efektívnym a náročnejším na koordináciu s ostatnými systémami.";
                break;
            case 2:
                explanationText.text = "Prevádzka v neskorých večerných hodinách presúva dopyt mimo špičky, čím pomáha účinnejšie vyvažovať energetický systém.";
                break;
        }
    }
}
