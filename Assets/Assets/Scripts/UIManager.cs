using UnityEngine;
using System.Collections.Generic;
using TMPro;

public class UIManager : MonoBehaviour
{
    public StartPanelController PanelInicio;
    public GameObject PanelBusqueda;
    public GameObject PanelPendientes;
    public GameObject PanelInformacion;
    public GameObject PanelExporte;

    public GameObject PrefabSolicitud;

    public Organizer organizer; 

    List<GameObject> SolicitudesInstanciadas = new List<GameObject>();

    public static UIManager Instancia;

    public delegate void UIDelegados();
    public UIDelegados DocumentoCargado;

    private void Awake()
    {
        if (Instancia == null)
        {
            Instancia = this;
        }
        else
        {
            Destroy(gameObject);
        }
    }
    void Start()
    {
        DocumentoCargado += () => SpawnSolicitudes(PanelInicio.Content,PrefabSolicitud);
        DocumentoCargado += () => ModificarTextosInicio();
        DocumentoCargado += ShowSolicitudes;
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void SpawnSolicitudes(GameObject Content, GameObject Prefab)
    {
        for (int i = 0; i < organizer.InformationDictionary1.Count; i++)
        {
            GameObject NewObj = Instantiate(Prefab, Content.transform);
            NewObj.SetActive(false);
            SolicitudesInstanciadas.Add(NewObj);
        }
    }

    public void ShowSolicitudes()
    {
        foreach (var item in organizer.InformationDictionary1)
        {
            GameObject SearchedButtom = SolicitudesInstanciadas.Find(iten => iten.activeSelf == false);
            SearchedButtom.SetActive(true);
            if (SearchedButtom.TryGetComponent(out SlotSolicitud Slot))
            {
                Slot.ModificarTextos("PTS: "+organizer.CheckListDictionary1[item.Key].TotalValue.ToString(),item.Key,item.Value.NombreCompleto);
            }
        }
    }

    public void DesactivarSolicitudes()
    {
        for (int i = 0; i < SolicitudesInstanciadas.Count; i++)
        {
            SolicitudesInstanciadas[i].SetActive(false);
        }
    }

    public void ModificarTextosInicio()
    {
        PanelInicio.ModificarTextos(organizer.InformationDictionary1.Count.ToString(), organizer.CountPendings().ToString(), "0");
    }
}
