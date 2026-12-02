using UnityEngine;
using TMPro;

public class SlotSolicitud : MonoBehaviour
{
    public TextMeshProUGUI PTS;
    public TextMeshProUGUI NumeroDeDocumento;
    public TextMeshProUGUI NombreCompleto;

    public void ModificarTextos(string Pts, string NumDoc, string Nombre)
    {
        PTS.text = Pts;
        NombreCompleto.text = Nombre;
        NumeroDeDocumento.text = NumDoc;
    }
}
