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
    void Start()
    {
    }

    void ReadExcelFile(string ruta)
    {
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


                if (tabla.Rows.Count > 0)
                {

                    for (int i = 0; i < tabla.Rows.Count; i++)
                    {
                        Organizer.AddInformation(tabla.Rows[i][3].ToString(), Organizer.CreateIC(tabla, i));

                    }
                }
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


}