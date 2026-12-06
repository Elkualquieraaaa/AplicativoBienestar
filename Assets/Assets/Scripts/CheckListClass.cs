using System.Collections.Generic;
using System.Collections;
using UnityEngine;

[System.Serializable]
public class CheckListClass
{
    public int TotalValue = 0;

    public Requirement Discapacidad = new Requirement(15,"Certificado de discapacidad");
    public Requirement Comunidades = new Requirement(15, "Pertenece a comunidad NARP, ROM o Pueblos indígenas");
    public Requirement Campesino = new Requirement(15, "Pertenece a poblacion campesino");
    public Requirement MadrePadre = new Requirement(10,"Certificado Madre/padre Cabeza de hogar");
    public Requirement ConflictoArmado = new Requirement(10, "Red Unidos o Victima del Conflicto Armado.");
    public Requirement Embarazo = new Requirement(10,"En embarazo o estado de de lactancia");
    public Requirement Violecia = new Requirement(10, "Aprendiz victima de violencia");
    public Requirement SisbenA = new Requirement(10, "Puntaje SISBEN A 1,2,3,4 y 5");
    public Requirement Desplazamiento = new Requirement(5, "Aprendiz en situación de desplazamiento por fenómenos naturales");
    public Requirement SisbenB = new Requirement(5, "Puntaje SISBEN B 1,2,3,4,5,6 y 7");
    public Requirement Representante = new Requirement(5, "representante elegido según normatividad");
    public Requirement Semillero = new Requirement(5, "aprendiz que participa en: semillero");
}

[System.Serializable]

public class Requirement
{
    public int Value;
    public string TituloDelRequerimiento;


    public Status Status = Status.SinRevisar;
    public bool Entregado = false;

    public Requirement(int value, string tituloDelRequerimiento)
    {
        Value = value;
        TituloDelRequerimiento = tituloDelRequerimiento;
    }
}

public enum Status
{
    Valido,
    NoValido,
    SinRevisar
}
