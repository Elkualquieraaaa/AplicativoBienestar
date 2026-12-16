using TMPro;
using UnityEngine;
using UnityEngine.UI;
using static System.Windows.Forms.LinkLabel;

public class MasInfoPanel : MonoBehaviour
{
    [SerializeField] TextMeshProUGUI DocumentType;
    [SerializeField] TextMeshProUGUI Dateofissuance;
    [SerializeField] TextMeshProUGUI Birthday;
    [SerializeField] TextMeshProUGUI Gender;
    [SerializeField] TextMeshProUGUI Personalphone;
    [SerializeField] TextMeshProUGUI Address;
    [SerializeField] TextMeshProUGUI Format;
    [SerializeField] TextMeshProUGUI Program;
    [SerializeField] TextMeshProUGUI Levelofeducation;
    [SerializeField] TextMeshProUGUI Typeoftraining;
    [SerializeField] Button Document;
    [SerializeField] Button Sheet;
    [SerializeField] Button Receive;
    [SerializeField] Button EPS;

    public void ModifyTexts(InformationClass info)
    {
        DocumentType.text = "Tipo de documento: "+ info.TipoDocumento;
        Dateofissuance.text = "Fecha de expedicion: " +info.FechaDeExpedicion;
        Birthday.text = "Fecha de nacimiento " + info.FechaDeNacimiento;
        Gender.text = "Genero: " + info.Genero;
        Personalphone.text = "Telefono personal: " +info.AlternativaTelefono;
        Address.text = "Direccion: " + info.Direccion;
        Format.text = "Modalidad de formacion: " + info.Modalidad;
        Program.text = "Programa: " + info.Programa;
        Levelofeducation.text = "Nivel de formación: " + info.NivelFormacion;
        Typeoftraining.text = "Jornada de Formacion: " + info.Jornada;
        Document.onClick.RemoveAllListeners();
        Sheet.onClick.RemoveAllListeners();
        Receive.onClick.RemoveAllListeners();
        EPS.onClick.RemoveAllListeners();

        if (!string.IsNullOrEmpty(info.DocumentoDeIdentidad) || !string.IsNullOrWhiteSpace(info.DocumentoDeIdentidad))
        {
            Document.interactable = true;
            Document.onClick.AddListener(() =>
            {
                Application.OpenURL(info.DocumentoDeIdentidad);
            });
        }
        else
        {
            Document.interactable = false;
        }
        if (!string.IsNullOrEmpty(info.DocumentoDeIdentidad) || !string.IsNullOrWhiteSpace(info.DocumentoDeIdentidad))
        {
            Sheet.interactable = true;
            Sheet.onClick.AddListener(() =>
            {
                Application.OpenURL(info.FichaSocioeconimica);
            });
        }
        else
        {
            Sheet.interactable = false;
        }
        if (!string.IsNullOrEmpty(info.FotocopiaDeRecibo) || !string.IsNullOrWhiteSpace(info.FotocopiaDeRecibo))
        {
            Receive.interactable = true;
            Receive.onClick.AddListener(() =>
            {
                Application.OpenURL(info.FotocopiaDeRecibo);
            });
        }
        else
        {
            Receive.interactable = false;
        }
        if (!string.IsNullOrEmpty(info.CertificadoEPS) || !string.IsNullOrWhiteSpace(info.CertificadoEPS))
        {
            EPS.interactable = true;
            EPS.onClick.AddListener(() =>
            {
                Application.OpenURL(info.CertificadoEPS);
            });
        }
        else
        {
            EPS.interactable = false;
        }
    }
}
