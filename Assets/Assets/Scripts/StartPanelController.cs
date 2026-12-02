using UnityEngine;
using TMPro;

public class StartPanelController : MonoBehaviour
{
    public GameObject Content;
    public TextMeshProUGUI Total;
    public TextMeshProUGUI Pendientes;
    public TextMeshProUGUI ConNovedades;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void ModificarTextos(string TotalN, string Pendients, string Novedades)
    {
        Total.text = "Total Solicitudes: " + TotalN;
        Pendientes.text = "Pendientes de revision: " + Pendients;
        ConNovedades.text = "Solicitudes con novedades: " + Novedades;
    }
}
