using UnityEngine;
using System.Collections.Generic;

[System.Serializable]
public class InformationClass
{
    public string MarcaDeTiempo;
    public string NombreCompleto;
    public string TipoDocumento;
    public string FechaDeNacimiento;
    public string FechaDeExpedicion;
    public string Genero;
    public string NumeroDeFicha;
    public string Modalidad;
    public string Programa;
    public string Jornada;
    public string NivelFormacion;
    public string Centro;
    public string Correo;
    public string Telefono;
    public string AlternativaTelefono;
    public string Direccion;
    public string DocumentoDeIdentidad;
    public string FichaSocioeconimica;
    public string FotocopiaDeRecibo;
    public string CertificadoEPS;
    public string CertificadoVDCA;
    public string PutajeSisben;
    public string CertificadoPoblacionCampesino;
    public string CertificadoComunidades;
    public string CertificadoDiscapacidad;
    public string CertificadoMadreoPadre;
    public string CertificadoEmbarazo;
    public string VIctimaDeViolecia;
    public string Desplazamiento;
    public string Vocero;
    public string AprendizSemillero;
    public string TipoDeCuenta;
    public string Entidad;
    public string NumeroCuenta;
    public string CertificadoCuenta;

    public bool Exportar;

    public Novedades Novedad = new();
}

public class Novedades
{
    public Novedad novedad = Novedad.Ninguna;
    public string Especificacion;
}

public enum Novedad
{
    Ninguna,
    Adjudicado,
    ContratoAprendizaje,
    Retirado,
    Cancelado,
    Duplicado,
    Practica,
    Sininfo,
    NoestaenSofia
}
