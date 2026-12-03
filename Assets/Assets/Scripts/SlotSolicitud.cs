using UnityEngine;
using TMPro;
using UnityEngine.UI;

public class SlotSolicitud : MonoBehaviour
{
    public TextMeshProUGUI PTS;
    public TextMeshProUGUI NumeroDeDocumento;
    public TextMeshProUGUI NombreCompleto;
    public string Key;

    public Button button;

    public Color GreenColor;
    public Color RedColor;

    public Shadow Shadow;

    public void ModificarTextos(string Pts, string NumDoc, string Nombre, bool pending)
    {
        PTS.text = Pts;
        NombreCompleto.text = Nombre;
        NumeroDeDocumento.text = NumDoc;

        if (pending == false)
        {
            Shadow.effectColor = GreenColor;
        }
        else
        {
            Shadow.effectColor = RedColor;
        }
    }
}
