using Newtonsoft.Json;
using System.Collections;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Linq;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Rendering.Universal;

public class Organizer : MonoBehaviour
{
    [SerializeField] Dictionary<string, InformationClass> InformationDictionary = new();
    [SerializeField] Dictionary<string, CheckListClass> CheckListDictionary = new();

    public Dictionary<string, InformationClass> InformationDictionary1 { get => InformationDictionary; set => InformationDictionary = value; }
    public Dictionary<string, CheckListClass> CheckListDictionary1 { get => CheckListDictionary; set => CheckListDictionary = value; }

    string RutaGuardado => Path.Combine(Application.persistentDataPath, "progreso_bienestar.json");


    public class Data
    {
        public Dictionary<string, InformationClass> InformationDictionary = new();
        public Dictionary<string, CheckListClass> CheckListDictionary = new();

        public Data(Dictionary<string, InformationClass> informationDictionary, Dictionary<string, CheckListClass> checkListDictionary)
        {
            InformationDictionary = informationDictionary;
            CheckListDictionary = checkListDictionary;
        }
    }

    void Start()
    {

    }

    public void AddInformation(string IdNum, InformationClass Content)
    {
        if (!InformationDictionary1.ContainsKey(IdNum))
        {
            InformationDictionary1.Add(IdNum, Content);
            AddCheckLists(IdNum, Content);
        }
        //else
        //{
        //    Debug.LogError("Los datos ya estan digitados");
        //}
    }

    string ReadOnlyDate(object celda)
    {
        if (celda is System.DateTime fecha)
            return fecha.ToString("dd/MM/yyyy");

        return celda?.ToString().Trim() ?? "";
    }

    public void AddCheckLists(string IdNum, InformationClass Content)
    {
        CheckListClass clase = new CheckListClass();

        if (!string.IsNullOrWhiteSpace(Content.CertificadoDiscapacidad))
        {
            clase.Discapacidad.Entregado = true;
            clase.Discapacidad.Status = Status.SinRevisar;
        }

        if (!string.IsNullOrWhiteSpace(Content.CertificadoComunidades))
        {
            clase.Comunidades.Entregado = true;
            clase.Comunidades.Status = Status.SinRevisar;
        }

        if (!string.IsNullOrWhiteSpace(Content.CertificadoPoblacionCampesino))
        {
            clase.Campesino.Entregado = true;
            clase.Campesino.Status = Status.SinRevisar;
        }

        if (!string.IsNullOrWhiteSpace(Content.CertificadoMadreoPadre))
        {
            clase.MadrePadre.Entregado = true;
            clase.MadrePadre.Status = Status.SinRevisar;
        }

        if (!string.IsNullOrWhiteSpace(Content.CertificadoVDCA))
        {
            clase.ConflictoArmado.Entregado = true;
            clase.ConflictoArmado.Status = Status.SinRevisar;
        }

        if (!string.IsNullOrWhiteSpace(Content.CertificadoEmbarazo))
        {
            clase.Embarazo.Entregado = true;
            clase.Embarazo.Status = Status.SinRevisar;
        }

        if (!string.IsNullOrWhiteSpace(Content.VIctimaDeViolecia))
        {
            clase.Violecia.Entregado = true;
            clase.Violecia.Status = Status.SinRevisar;
        }

        if (!string.IsNullOrWhiteSpace(Content.PutajeSisben))
        {
            clase.SisbenA.Entregado = true;
            clase.SisbenA.Status = Status.SinRevisar;
            clase.SisbenB.Entregado = true;
            clase.SisbenB.Status = Status.SinRevisar;
        }

        if (!string.IsNullOrWhiteSpace(Content.Desplazamiento))
        {
            clase.Desplazamiento.Entregado = true;
            clase.Desplazamiento.Status = Status.SinRevisar;
        }

        if (Content.Vocero == "SI" || Content.Vocero == "Si" || Content.Vocero == "si")
        {
            clase.Representante.Entregado = true;
            clase.Representante.Status = Status.SinRevisar;
        }
        if (Content.AprendizSemillero == "SI" || Content.AprendizSemillero == "Si" || Content.AprendizSemillero == "si")
        {
            clase.Semillero.Entregado = true;
            clase.Semillero.Status = Status.SinRevisar;
        }

        CheckListDictionary1.Add(IdNum, clase);
    }

    public int CountPendings()
    {
        int Num = 0;

        foreach (var item in CheckListDictionary)
        {
            if (VerifyPendings(item.Value))
            {
                Num++;
            }
        }

        return Num;
    }

    public int CountNewReleases()
    {
        int Num = 0;

        foreach (var item in InformationDictionary)
        {
            if (item.Value.Novedad.novedad != Novedad.Ninguna)
            {
                Num++;
            }
        }

        return Num;
    }

    public bool VerifyPendings(CheckListClass checklist)
    {
        if (checklist.Discapacidad.Entregado == true && checklist.Discapacidad.Status == Status.SinRevisar)
        {
            return true;
        }

        if (checklist.Comunidades.Entregado == true && checklist.Comunidades.Status == Status.SinRevisar)
        {
            return true;
        }

        if (checklist.Campesino.Entregado == true && checklist.Campesino.Status == Status.SinRevisar)
        {
            return true;
        }

        if (checklist.MadrePadre.Entregado == true && checklist.MadrePadre.Status == Status.SinRevisar)
        {
            return true;
        }

        if (checklist.ConflictoArmado.Entregado == true && checklist.ConflictoArmado.Status == Status.SinRevisar)
        {
            return true;
        }

        if (checklist.Embarazo.Entregado == true && checklist.Embarazo.Status == Status.SinRevisar)
        {
            return true;
        }

        if (checklist.Violecia.Entregado == true && checklist.Violecia.Status == Status.SinRevisar)
        {
            return true;
        }

        if (checklist.SisbenA.Entregado == true && checklist.SisbenA.Status == Status.SinRevisar || checklist.SisbenB.Entregado == true && checklist.SisbenB.Status == Status.SinRevisar)
        {
            return true;
        }

        if (checklist.Desplazamiento.Entregado == true && checklist.Desplazamiento.Status == Status.SinRevisar)
        {
            return true;
        }

        if (checklist.Representante.Entregado == true && checklist.Representante.Status == Status.SinRevisar)
        {
            return true;
        }

        if (checklist.Semillero.Entregado == true && checklist.Semillero.Status == Status.SinRevisar)
        {
            return true;
        }

        return false;
    }

    public InformationClass ProvideInformation(string IdNum)
    {
        if (InformationDictionary1.ContainsKey(IdNum))
        {
            return InformationDictionary1[IdNum];
        }
        else
        {
            return null;
        }
    }

    public CheckListClass ProvideCheckList(string IdNum)
    {
        if (CheckListDictionary1.ContainsKey(IdNum))
        {
            return CheckListDictionary1[IdNum];
        }
        else
        {
            return null;
        }
    }

    public List<string> ProvidePendingApplications()
    {
        List<string> PendingsKeys = new();

        foreach (var item in CheckListDictionary1)
        {
            if (VerifyPendings(item.Value))
            {
                PendingsKeys.Add(item.Key);
            }
        }

        return PendingsKeys;
    }

    public InformationClass CreateIC(DataTable Tabla, int ActualRow)
    {
        InformationClass Content = new InformationClass();

        Content.MarcaDeTiempo = Tabla.Rows[ActualRow][0].ToString();
        Content.NombreCompleto = Tabla.Rows[ActualRow][1].ToString();
        Content.TipoDocumento = Tabla.Rows[ActualRow][2].ToString();
        Content.FechaDeNacimiento = ReadOnlyDate(Tabla.Rows[ActualRow][4]);
        Content.FechaDeExpedicion = ReadOnlyDate(Tabla.Rows[ActualRow][5]);
        Content.Genero = Tabla.Rows[ActualRow][6].ToString();
        Content.NumeroDeFicha = Tabla.Rows[ActualRow][7].ToString();
        Content.Modalidad = Tabla.Rows[ActualRow][8].ToString();
        Content.Programa = Tabla.Rows[ActualRow][9].ToString();
        Content.Jornada = Tabla.Rows[ActualRow][10].ToString();
        Content.NivelFormacion = Tabla.Rows[ActualRow][11].ToString();
        Content.Centro = Tabla.Rows[ActualRow][12].ToString();
        Content.Correo = Tabla.Rows[ActualRow][13].ToString();
        Content.Telefono = Tabla.Rows[ActualRow][14].ToString();
        Content.AlternativaTelefono = Tabla.Rows[ActualRow][15].ToString();
        Content.Direccion = Tabla.Rows[ActualRow][16].ToString();
        Content.DocumentoDeIdentidad = Tabla.Rows[ActualRow][17].ToString();
        Content.FichaSocioeconimica = Tabla.Rows[ActualRow][18].ToString();
        Content.FotocopiaDeRecibo = Tabla.Rows[ActualRow][19].ToString();
        Content.CertificadoEPS = Tabla.Rows[ActualRow][20].ToString();
        Content.CertificadoVDCA = Tabla.Rows[ActualRow][21].ToString();
        Content.PutajeSisben = Tabla.Rows[ActualRow][22].ToString();
        Content.CertificadoPoblacionCampesino = Tabla.Rows[ActualRow][23].ToString();
        Content.CertificadoComunidades = Tabla.Rows[ActualRow][24].ToString();
        Content.CertificadoDiscapacidad = Tabla.Rows[ActualRow][25].ToString();
        Content.CertificadoMadreoPadre = Tabla.Rows[ActualRow][26].ToString();
        Content.CertificadoEmbarazo = Tabla.Rows[ActualRow][27].ToString();
        Content.VIctimaDeViolecia = Tabla.Rows[ActualRow][28].ToString();
        Content.Desplazamiento = Tabla.Rows[ActualRow][29].ToString();
        Content.Vocero = Tabla.Rows[ActualRow][30].ToString();
        Content.AprendizSemillero = Tabla.Rows[ActualRow][31].ToString();
        Content.TipoDeCuenta = Tabla.Rows[ActualRow][32].ToString();
        Content.Entidad = Tabla.Rows[ActualRow][33].ToString();
        Content.NumeroCuenta = Tabla.Rows[ActualRow][34].ToString();
        Content.CertificadoCuenta = Tabla.Rows[ActualRow][35].ToString();

        return Content;
    }

    public List<Requirement> ProvideRequirementsList(string key)
    {
        List<Requirement> requirements = new();


        CheckListClass Temporal = ProvideCheckList(key);

        if (Temporal.Discapacidad.Entregado == true)
        {
            requirements.Add(Temporal.Discapacidad);
        }

        if (Temporal.Comunidades.Entregado == true)
        {
            requirements.Add(Temporal.Comunidades);
        }

        if (Temporal.Campesino.Entregado == true)
        {
            requirements.Add(Temporal.Campesino);
        }

        if (Temporal.MadrePadre.Entregado == true)
        {
            requirements.Add(Temporal.MadrePadre);
        }

        if (Temporal.ConflictoArmado.Entregado == true)
        {
            requirements.Add(Temporal.ConflictoArmado);
        }

        if (Temporal.Embarazo.Entregado == true)
        {
            requirements.Add(Temporal.Embarazo);
        }

        if (Temporal.Violecia.Entregado == true)
        {
            requirements.Add(Temporal.Violecia);
        }

        if (Temporal.SisbenA.Entregado == true || Temporal.SisbenB.Entregado == true)
        {
            requirements.Add(Temporal.SisbenA);
            requirements.Add(Temporal.SisbenB);
        }

        if (Temporal.Desplazamiento.Entregado == true)
        {
            requirements.Add(Temporal.Desplazamiento);
        }

        if (Temporal.Representante.Entregado == true)
        {
            requirements.Add(Temporal.Representante);
        }

        if (Temporal.Semillero.Entregado == true)
        {
            requirements.Add(Temporal.Semillero);
        }

        return requirements;
    }

    public string ProvideDocumentLink(string key, string requirementtitle)
    {
        InformationClass temporalinfo = InformationDictionary[key];
        CheckListClass temporalchecklist = CheckListDictionary[key];

        if (temporalchecklist.Discapacidad.TituloDelRequerimiento == requirementtitle)
        {
            return temporalinfo.CertificadoDiscapacidad;
        }

        if (temporalchecklist.Comunidades.TituloDelRequerimiento == requirementtitle)
        {
            return temporalinfo.CertificadoComunidades;
        }

        if (temporalchecklist.Campesino.TituloDelRequerimiento == requirementtitle)
        {
            return temporalinfo.CertificadoPoblacionCampesino;
        }

        if (temporalchecklist.MadrePadre.TituloDelRequerimiento == requirementtitle)
        {
            return temporalinfo.CertificadoMadreoPadre;
        }

        if (temporalchecklist.ConflictoArmado.TituloDelRequerimiento == requirementtitle)
        {
            return temporalinfo.CertificadoVDCA;
        }

        if (temporalchecklist.Embarazo.TituloDelRequerimiento == requirementtitle)
        {
            return temporalinfo.CertificadoEmbarazo;
        }

        if (temporalchecklist.Violecia.TituloDelRequerimiento == requirementtitle)
        {
            return temporalinfo.VIctimaDeViolecia;
        }

        if (temporalchecklist.SisbenA.TituloDelRequerimiento == requirementtitle || temporalchecklist.SisbenB.TituloDelRequerimiento == requirementtitle)
        {
            return temporalinfo.PutajeSisben;
        }

        if (temporalchecklist.Desplazamiento.TituloDelRequerimiento == requirementtitle)
        {
            return temporalinfo.Desplazamiento;
        }

        if (temporalchecklist.Representante.TituloDelRequerimiento == requirementtitle)
        {
            return null;
        }

        if (temporalchecklist.Semillero.TituloDelRequerimiento == requirementtitle)
        {
            return null;
        }

        Debug.LogWarning("El documento pedido no existe");
        return null;
    }

    public int ProvideScore(string key)
    {
        int TotalScore = 0;

        List<Requirement> list = ProvideRequirementsList(key);

        foreach (var item in list)
        {
            if (item.Status == Status.Valido)
            {
                TotalScore += item.Value;
            }
        }

        return TotalScore;
    }

    public List<string> FilterByNewRelease(Novedad novedad)
    {
        List<string> keys = new();

        foreach (var item in InformationDictionary)
        {
            if (item.Value.Novedad.novedad == novedad)
            {
                keys.Add(item.Key);
            }
        }
        return keys;
    }

    public void ActualizeRequirement(string Key, string requirement, Status status)
    {
        CheckListClass Temporal = ProvideCheckList(Key);

        if (Temporal.Discapacidad.TituloDelRequerimiento == requirement)
        {
            CheckListDictionary[Key].Discapacidad.Status = status;
        }

        if (Temporal.Comunidades.TituloDelRequerimiento == requirement)
        {
            CheckListDictionary[Key].Comunidades.Status = status;
        }

        if (Temporal.Campesino.TituloDelRequerimiento == requirement)
        {
            CheckListDictionary[Key].Campesino.Status = status;
        }

        if (Temporal.MadrePadre.TituloDelRequerimiento == requirement)
        {
            CheckListDictionary[Key].MadrePadre.Status = status;
        }

        if (Temporal.ConflictoArmado.TituloDelRequerimiento == requirement)
        {
            CheckListDictionary[Key].ConflictoArmado.Status = status;
        }

        if (Temporal.Embarazo.TituloDelRequerimiento == requirement)
        {
            CheckListDictionary[Key].Embarazo.Status = status;
        }

        if (Temporal.Violecia.TituloDelRequerimiento == requirement)
        {
            CheckListDictionary[Key].Violecia.Status = status;
        }

        if (Temporal.SisbenA.TituloDelRequerimiento == requirement)
        {
            CheckListDictionary[Key].SisbenA.Status = status;
        }

        if (Temporal.SisbenB.TituloDelRequerimiento == requirement)
        {
            CheckListDictionary[Key].SisbenB.Status = status;
        }

        if (Temporal.Desplazamiento.TituloDelRequerimiento == requirement)
        {
            CheckListDictionary[Key].Desplazamiento.Status = status;
        }

        if (Temporal.Representante.TituloDelRequerimiento == requirement)
        {
            CheckListDictionary[Key].Representante.Status = status;
        }

        if (Temporal.Semillero.TituloDelRequerimiento == requirement)
        {
            CheckListDictionary[Key].Semillero.Status = status;
        }
    }

    public void ActualizeNovedad(string key, Novedad novedad, string Especificacion)
    {
        Novedades nov = new();

        nov.novedad = novedad;

        if (!string.IsNullOrWhiteSpace(Especificacion))
        {
            nov.Especificacion = Especificacion;
        }

        Debug.Log("se guardo: " + Especificacion);

        InformationDictionary[key].Novedad = nov;

        SaveData();
    }

    public void ActualizeScore(string key)
    {
        CheckListDictionary[key].TotalValue = ProvideScore(key);

        SaveData();
    }

    public Status ReturnNewStatus(int num)
    {
        Status newStatus;

        if (num == 0)
        {
            newStatus = Status.SinRevisar;
        }
        else if (num == 1)
        {
            newStatus = Status.Valido;
        }
        else
        {
            newStatus = Status.NoValido;
        }

        return newStatus;
    }

    public int ReturnOpcion(Status status)
    {
        int num;

        if (status == Status.SinRevisar)
        {
            num = 0;
        }
        else if (status == Status.Valido)
        {
            num = 1;
        }
        else
        {
            num = 2;
        }

        return num;
    }

    public List<string> OrganizeByPoints()
    {
        return CheckListDictionary
    .OrderByDescending(item => item.Value.TotalValue)
    .Select(item => item.Key)
    .ToList();
    }

    public void SaveData()
    {
        Data data = new Data(InformationDictionary, CheckListDictionary);

        string json = JsonConvert.SerializeObject(data, Formatting.Indented);

        File.WriteAllText(RutaGuardado, json);

        Debug.Log("Datos Guardados Con exito en " + RutaGuardado);
    }

    public bool LoadData()
    {
        if (!File.Exists(RutaGuardado))
        {
            return false;
        }

        string json = File.ReadAllText(RutaGuardado);

        Data data = JsonConvert.DeserializeObject<Data>(json);

        if (data != null)
        {
            InformationDictionary = data.InformationDictionary ?? new Dictionary<string, InformationClass>();
            CheckListDictionary = data.CheckListDictionary ?? new Dictionary<string, CheckListClass>();

            return true;
        }

        return false;
    }
}
