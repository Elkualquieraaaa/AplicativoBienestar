using System.Collections;
using System.Collections.Generic;
using System.Data;
using UnityEngine;

public class Organizer : MonoBehaviour
{
    [SerializeField] Dictionary<string, InformationClass> InformationDictionary;
    [SerializeField] Dictionary<string, CheckListClass> CheckListDictionary;

    public Dictionary<string, InformationClass> InformationDictionary1 { get => InformationDictionary; set => InformationDictionary = value; }
    public Dictionary<string, CheckListClass> CheckListDictionary1 { get => CheckListDictionary; set => CheckListDictionary = value; }

    void Start()
    {
        InformationDictionary1 = new Dictionary<string, InformationClass>();
        CheckListDictionary1 = new Dictionary<string, CheckListClass>();
    }

    void Update()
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

        CheckListDictionary1.Add(IdNum,clase);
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

    public List<string> ProvidePending()
    {
        List<string> PendingsKeys = new ();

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
        Content.FechaDeNacimiento = Tabla.Rows[ActualRow][4].ToString();
        Content.FechaDeExpedicion = Tabla.Rows[ActualRow][5].ToString();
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
}
