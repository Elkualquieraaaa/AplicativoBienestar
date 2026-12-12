using ExcelDataReader;
using SFB;
using SimpleFileBrowser;
using System.Data;
using System.IO;
using System.Text;
using UnityEngine;

public class ExcelReader : MonoBehaviour
{
    public Organizer Organizer;


    private void Awake()
    {
        QualitySettings.vSyncCount = 0;
        Application.targetFrameRate = 30;
    }
    void Start()
    {
    }

    void ReadExcelFile(string ruta)
    {

        System.Text.Encoding.RegisterProvider(System.Text.CodePagesEncodingProvider.Instance);

        using (FileStream stream = File.Open(ruta, FileMode.Open, FileAccess.Read, FileShare.ReadWrite))
        {
            using (IExcelDataReader reader = ExcelReaderFactory.CreateReader(stream))
            {
                DataSet resultado = reader.AsDataSet(new ExcelDataSetConfiguration()
                {
                    ConfigureDataTable = (_) => new ExcelDataTableConfiguration()
                    {
                        UseHeaderRow = true
                    }
                });

                DataTable tabla = resultado.Tables[0];

                Debug.Log($"Pestaña: {tabla.TableName} | Total filas: {tabla.Rows.Count}");


                if (!CheckFile(tabla))
                {
                    Debug.Log("El archivo no coincide con la plantilla solicitada");
                    StartCoroutine(UIManager.Instancia.ActivarAdvertencia());
                    return;
                }

                if (tabla.Rows.Count > 0)
                {

                    for (int i = 0; i < tabla.Rows.Count; i++)
                    {
                        Organizer.AddInformation(tabla.Rows[i][3].ToString(), Organizer.CreateIC(tabla, i));

                    }
                }

                Organizer.SaveData();

                UIManager.Instancia.DocumentoCargado?.Invoke();
            }
        }
    }


    public void SelectFile()
    {
        var extensiones = new[] {
        new ExtensionFilter("Archivos Excel", "xlsx", "xls")
    };

        string[] rutas = StandaloneFileBrowser.OpenFilePanel("Seleccionar Excel", "", extensiones, false);

        if (rutas.Length > 0 && !string.IsNullOrEmpty(rutas[0]))
        {
            string rutaElegida = rutas[0];
            Debug.Log("Archivo seleccionado: " + rutaElegida);
            ReadExcelFile(rutaElegida);
        }
    }

    public bool CheckFile(DataTable tabla)
    {

        int columnasEsperadas = 35;
        if (tabla == null || tabla.Columns.Count < columnasEsperadas)
        {
            return false;
        }

        if (tabla.Rows.Count == 0)
        {
            return false;
        }

        string[] titulosEsperados = {
        "Marca temporal",
        "Nombre  y Apellidos completo ",
        "Tipo de documento",
        "Numero de documento",
        "Fecha de Nacimiento",
        "Fecha Expedición del Documento"
    };

        for (int i = 0; i < titulosEsperados.Length; i++)
        {
            string tituloActual = tabla.Columns[i].ColumnName.Trim();

            if (!string.Equals(tituloActual, titulosEsperados[i].Trim(), System.StringComparison.OrdinalIgnoreCase))
            {
                return false;
            }
        }

        return true;
    }


}