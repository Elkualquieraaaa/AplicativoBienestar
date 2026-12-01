using System.Collections.Generic;
using System.Collections;
using UnityEngine;

[System.Serializable]
public class CheckListClass
{
    public int TotalValue = 0;

    public Requirement Discapacidad = new Requirement(15);
    public Requirement Comunidades = new Requirement(15);
    public Requirement Campesino = new Requirement(15);
    public Requirement MadrePadre = new Requirement(10);
    public Requirement ConflictoArmado = new Requirement(10);
    public Requirement Embarazo = new Requirement(10);
    public Requirement Violecia = new Requirement(10);
    public Requirement SisbenA = new Requirement(10);
    public Requirement Desplazamiento = new Requirement(5);
    public Requirement SisbenB = new Requirement(5);
    public Requirement Representante = new Requirement(5);
    public Requirement Semillero = new Requirement(5);
}

[System.Serializable]

public class Requirement
{
    public int Value;
    public Status Status = Status.SinRevisar;
    public bool Entregado = false;

    public Requirement(int value)
    {
        Value = value;
    }
}

public enum Status
{
    Valido,
    NoValido,
    SinRevisar
}
