using UnityEngine;
using TMPro;
using UnityEngine.UI;

public class NovedadPanel : MonoBehaviour
{
    public TMP_InputField Text;
    [SerializeField] TMP_Dropdown Dropdown;
    public Button Cancel;
    public Button Save;

    void Start()
    {

    }

    // Update is called once per frame
    void Update()
    {

    }

    public void ActualizarPanel(Novedad novedad, string especificacion)
    {
        AsignOption(novedad);

        if (string.IsNullOrEmpty(especificacion) || string.IsNullOrWhiteSpace(especificacion))
        {
            Text.text = "";
        }
        else
        {
            Text.text = especificacion;
        }
    }

    public void AsignOption(Novedad nov)
    {
        Dropdown.onValueChanged.RemoveAllListeners();

        if (nov == Novedad.Ninguna)
        {
            Dropdown.value = 0;
        }
        if (nov == Novedad.Adjudicado)
        {
            Dropdown.value = 1;
        }
        if (nov == Novedad.ContratoAprendizaje)
        {
            Dropdown.value = 2;
        }
        if (nov == Novedad.Retirado)
        {
            Dropdown.value = 3;
        }
        if (nov == Novedad.Cancelado)
        {
            Dropdown.value = 4;
        }
        if (nov == Novedad.Duplicado)
        {
            Dropdown.value = 5;
        }
        if (nov == Novedad.Practica)
        {
            Dropdown.value = 6;
        }
        if (nov == Novedad.Sininfo)
        {
            Dropdown.value = 7;
        }
        if (nov == Novedad.NoestaenSofia)
        {
            Dropdown.value = 8;
        }
    }

    public Novedad ReturnOption()
    {
        Dropdown.onValueChanged.RemoveAllListeners();

        if (Dropdown.value == 1)
        {
            return Novedad.Adjudicado;
        }
        if (Dropdown.value == 2)
        {
            return Novedad.ContratoAprendizaje;
        }
        if (Dropdown.value == 3)
        {
            return Novedad.Retirado;
        }
        if (Dropdown.value == 4)
        {
            return Novedad.Cancelado;
        }
        if (Dropdown.value == 5)
        {
            return Novedad.Duplicado;
        }
        if (Dropdown.value == 6)
        {
            return Novedad.Practica;
        }
        if (Dropdown.value == 7)
        {
            return Novedad.Sininfo;
        }
        if (Dropdown.value == 8)
        {
            return Novedad.NoestaenSofia;
        }

        return Novedad.Ninguna;
    }
}
