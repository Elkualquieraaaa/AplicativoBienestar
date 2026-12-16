using UnityEngine;
using System.Collections.Generic;
using TMPro;
using UnityEngine.UI;
public class RequirementUIControl : MonoBehaviour
{
    public TextMeshProUGUI text;
    public TMP_Dropdown dropdown;
    public Button linkbutton;

    public void ChangeText(string Text)
    {
        text.text = Text;
    }
}
