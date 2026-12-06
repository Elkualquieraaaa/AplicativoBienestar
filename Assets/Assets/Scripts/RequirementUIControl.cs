using UnityEngine;
using System.Collections.Generic;
using TMPro;
public class RequirementUIControl : MonoBehaviour
{
    public TextMeshProUGUI text;
    public TMP_Dropdown dropdown;

    public void ChangeText(string Text)
    {
        text.text = Text;
    }
}
