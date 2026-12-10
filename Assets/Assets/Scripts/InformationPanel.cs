using UnityEngine;
using TMPro;
using UnityEngine.UI;

public class InformationPanel : MonoBehaviour
{
    public TextMeshProUGUI Nombre;
    public TextMeshProUGUI Fecha;
    public TextMeshProUGUI Documento;
    public TextMeshProUGUI Ficha;
    public TextMeshProUGUI Telefono;
    public TextMeshProUGUI Correo;
    public TextMeshProUGUI Puntaje;

    public Button ButtonNovedad;

    public GameObject ContentRequirements;

    void Start()
    {
        
    }


    void Update()
    {
        
    }

    public void CambiarTextos(string Num,InformationClass information,CheckListClass Checklist)
    {
        Nombre.text = information.NombreCompleto;
        Fecha.text = "Fecha de solicitud "+information.MarcaDeTiempo;
        Documento.text = information.TipoDocumento + " " + Num;
        Ficha.text = "Numero de ficha: "+information.NumeroDeFicha;
        Telefono.text = "Telefono "+information.Telefono;
        Correo.text = "Correo: "+information.Correo;
        Puntaje.text = "Puntos: "+Checklist.TotalValue.ToString();
    }
}
