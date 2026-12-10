using UnityEngine;
using TMPro;
public class BusarPanel : MonoBehaviour
{
    public GameObject Content;
    public TMP_InputField inputField;
    public TMP_Dropdown dropdownNovedad;
    public TMP_Dropdown Filtrar;
    public GameObject textoSinresultados;


    public void ModifySearch()
    {
        if (dropdownNovedad.value == 0)
        {
            ActivarBusqueda();
        }
        else
        {
            ActivarDropdown();
        }
    }
    public void ActivarBusqueda()
    {
        Filtrar.gameObject.SetActive(false);
        inputField.gameObject.SetActive(true);
    }

    public void ActivarDropdown()
    {
        inputField.gameObject.SetActive(false);
        Filtrar.gameObject.SetActive(true);
    }

    public void ResetSearch()
    {
        Filtrar.gameObject.SetActive(false);
        inputField.gameObject.SetActive(true);

        Filtrar.SetValueWithoutNotify(0);
        dropdownNovedad.SetValueWithoutNotify(0);

        inputField.SetTextWithoutNotify("");
    }

    public Novedad ReturnOption()
    {
        if (Filtrar.value == 1)
        {
            return Novedad.Adjudicado;
        }
        if (Filtrar.value == 2)
        {
            return Novedad.ContratoAprendizaje;
        }
        if (Filtrar.value == 3)
        {
            return Novedad.Retirado;
        }
        if (Filtrar.value == 4)
        {
            return Novedad.Cancelado;
        }
        if (Filtrar.value == 5)
        {
            return Novedad.Duplicado;
        }
        if (Filtrar.value == 6)
        {
            return Novedad.Practica;
        }
        if (Filtrar.value == 7)
        {
            return Novedad.Sininfo;
        }
        if (Filtrar.value == 8)
        {
            return Novedad.NoestaenSofia;
        }

        return Novedad.Ninguna;
    }
}
