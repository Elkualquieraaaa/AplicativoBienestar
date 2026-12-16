using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.Rendering.Universal;

public class UIManager : MonoBehaviour
{
    public StartPanelController PanelInicio;
    public BusarPanel PanelBusqueda;
    public PendientesPanel PanelPendientes;
    public InformationPanel PanelInformacion;
    public GameObject PanelExporte;
    public NovedadPanel PanelNovedades;
    public MasInfoPanel Masinfopanel;

    public GameObject PanelAdvertencia;

    public GameObject PrefabSolicitud;

    public GameObject PrefabRequirement;

    public Organizer organizer;

    public List<GameObject> SolicitudesInstanciadasInicio = new List<GameObject>();

    List<GameObject> SolicitudesInstanciadasPendientes = new List<GameObject>();

    List<GameObject> SolicitudesInstanciadasBuscar = new List<GameObject>();

    List<GameObject> RequerimientosInstanciados = new();


    public static UIManager Instancia;

    public delegate void UIDelegados();
    public UIDelegados DocumentoCargado;
    public UIDelegados InicioPendientes;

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

        DocumentoCargado += () => SpawnSolicitudes(PanelInicio.Content, PanelPendientes.Content, PanelBusqueda.Content, PrefabSolicitud);
        DocumentoCargado += ActivarInicio;
        DocumentoCargado += ShowSolicitudes;
        DocumentoCargado += ShowPendientes;
    }
    void Start()
    {
        if (organizer.LoadData())
        {
            DocumentoCargado?.Invoke();
        }
    }


    public void ActivarInicio()
    {
        PanelPendientes.gameObject.SetActive(false);
        DesactivarSolicitudes(SolicitudesInstanciadasPendientes);

        PanelBusqueda.gameObject.SetActive(false);
        PanelBusqueda.ResetSearch();
        DesactivarSolicitudes(SolicitudesInstanciadasBuscar);

        DesactivarSolicitudes(RequerimientosInstanciados);

        PanelInformacion.gameObject.SetActive(false);

        PanelBusqueda.textoSinresultados.SetActive(false);

        ModificarTextosInicio();

        PanelInicio.gameObject.SetActive(true);

        ShowSolicitudes();
    }
    public void ActivarBuscar()
    {
        PanelPendientes.gameObject.SetActive(false);
        DesactivarSolicitudes(SolicitudesInstanciadasPendientes);

        PanelInicio.gameObject.SetActive(false);
        DesactivarSolicitudes(SolicitudesInstanciadasInicio);

        DesactivarSolicitudes(RequerimientosInstanciados);


        PanelInformacion.gameObject.SetActive(false);

        PanelBusqueda.gameObject.SetActive(true);

    }
    public void ActivarPendientes()
    {
        PanelInicio.gameObject.SetActive(false);
        DesactivarSolicitudes(SolicitudesInstanciadasInicio);

        PanelBusqueda.gameObject.SetActive(false);
        PanelBusqueda.ResetSearch();
        DesactivarSolicitudes(SolicitudesInstanciadasBuscar);

        DesactivarSolicitudes(RequerimientosInstanciados);

        PanelInformacion.gameObject.SetActive(false);

        PanelBusqueda.textoSinresultados.SetActive(false);

        PanelPendientes.gameObject.SetActive(true);

        ShowPendientes();


    }

    public void ActivarInformacion(string num)
    {
        PanelInformacion.ButtonNovedad.onClick.RemoveAllListeners();
        PanelInformacion.MasInfo.onClick.RemoveAllListeners();

        PanelInicio.gameObject.SetActive(false);
        DesactivarSolicitudes(SolicitudesInstanciadasInicio);

        PanelBusqueda.gameObject.SetActive(false);
        PanelBusqueda.ResetSearch();
        DesactivarSolicitudes(SolicitudesInstanciadasBuscar);

        PanelPendientes.gameObject.SetActive(false);
        DesactivarSolicitudes(SolicitudesInstanciadasPendientes);

        PanelBusqueda.textoSinresultados.SetActive(false);

        ShowRequirements(num);

        PanelInformacion.CambiarTextos(num, organizer.InformationDictionary1[num], organizer.CheckListDictionary1[num]);

        PanelInformacion.ButtonNovedad.onClick.AddListener(() =>
        {
            PanelNovedades.ActualizarPanel(organizer.InformationDictionary1[num].Novedad.novedad, organizer.InformationDictionary1[num].Novedad.Especificacion);
            ActivarNovedad(num);
        });
        PanelInformacion.MasInfo.onClick.AddListener(() =>
        {
            ActivarMasInfo(num);
        });

        PanelInformacion.gameObject.SetActive(true);
    }

    public void ActivarNovedad(string num)
    {
        PanelNovedades.Save.onClick.RemoveAllListeners();

        PanelNovedades.gameObject.SetActive(true);

        PanelNovedades.Cancel.onClick.AddListener(() =>
        {
            PanelNovedades.gameObject.SetActive(false);
        });

        PanelNovedades.Save.onClick.AddListener(() =>
        {
            organizer.ActualizeNovedad(num,PanelNovedades.ReturnOption(),PanelNovedades.Text.text);
            PanelNovedades.gameObject.SetActive(false);
        });


    }

    public void ActivarMasInfo(string num)
    {
        InformationClass info = organizer.InformationDictionary1[num];

        Masinfopanel.ModifyTexts(info);

        Masinfopanel.gameObject.SetActive(true);
    }

    public void SpawnSolicitudes(GameObject ContentInicio, GameObject ContentPendientes, GameObject ContentBuscar, GameObject Prefab)
    {
        DesactivarSolicitudes(SolicitudesInstanciadasBuscar);

        DesactivarSolicitudes(SolicitudesInstanciadasInicio);

        DesactivarSolicitudes(SolicitudesInstanciadasPendientes);

        DesactivarSolicitudes(RequerimientosInstanciados);

        if (SolicitudesInstanciadasInicio.Count == 0 || SolicitudesInstanciadasInicio.Count < organizer.InformationDictionary1.Count)
        {
            for (int i = 0; i < organizer.InformationDictionary1.Count; i++)
            {
                GameObject NewObj = Instantiate(Prefab, ContentInicio.transform);
                NewObj.SetActive(false);
                SolicitudesInstanciadasInicio.Add(NewObj);

                GameObject NewObj1 = Instantiate(Prefab, ContentPendientes.transform);
                NewObj1.SetActive(false);
                SolicitudesInstanciadasPendientes.Add(NewObj1);

                GameObject NewObj2 = Instantiate(Prefab, ContentBuscar.transform);
                NewObj2.SetActive(false);
                SolicitudesInstanciadasBuscar.Add(NewObj2);
            }
        }

        SpawnRequirements(PanelInformacion.ContentRequirements,PrefabRequirement);
    }

    public void SpawnRequirements(GameObject ContentInformationpanel, GameObject Prefab)
    {
        for (int i = 0; i < 15; i++)
        {
            GameObject NewObj = Instantiate(Prefab, ContentInformationpanel.transform);
            NewObj.SetActive(false);
            RequerimientosInstanciados.Add(NewObj);
        }
    }

    public void ShowSolicitudes()
    {
        List<string> List = organizer.OrganizeByPoints();

        if (PanelInicio.gameObject.activeSelf == true)
        {
            foreach (var item in List)
            {
                GameObject SearchedButtom = SolicitudesInstanciadasInicio.Find(iten => iten.activeSelf == false);
                SearchedButtom.SetActive(true);

                if (SearchedButtom.TryGetComponent(out SlotSolicitud Slot))
                {
                    Slot.ModificarTextos("PTS: " + organizer.CheckListDictionary1[item].TotalValue.ToString(), item, organizer.InformationDictionary1[item].NombreCompleto, organizer.VerifyPendings(organizer.CheckListDictionary1[item]));
                    Slot.button.onClick.RemoveAllListeners();
                    Slot.button.onClick.AddListener(() =>
                    {
                        ActivarInformacion(item);
                    });
                }
            }
        }
    }

    public void ShowResults()
    {
        DesactivarSolicitudes(SolicitudesInstanciadasBuscar);

        PanelBusqueda.textoSinresultados.SetActive(false);

        if (PanelBusqueda.inputField.gameObject.activeSelf == true)
        {
            string Temporal = PanelBusqueda.inputField.text.Trim();
            InformationClass info = organizer.ProvideInformation(Temporal);

            if (info != null)
            {

                GameObject SearchedButtom = SolicitudesInstanciadasBuscar.Find(iten => iten.activeSelf == false);
                SearchedButtom.SetActive(true);
                if (SearchedButtom.TryGetComponent(out SlotSolicitud Slot))
                {
                    Slot.ModificarTextos("PTS: " + organizer.CheckListDictionary1[Temporal].TotalValue.ToString(), Temporal, info.NombreCompleto, organizer.VerifyPendings(organizer.CheckListDictionary1[Temporal]));
                    Slot.button.onClick.RemoveAllListeners();
                    Slot.button.onClick.AddListener(() =>
                    {
                        ActivarInformacion(Temporal);
                    });
                }
            }
            else
            {
                PanelBusqueda.textoSinresultados.SetActive(true);
            }
        }
        else if(PanelBusqueda.Filtrar.gameObject.activeSelf == true && PanelBusqueda.ReturnOption() != Novedad.Ninguna)
        {
            List<string> keys = organizer.FilterByNewRelease(PanelBusqueda.ReturnOption());
            if (keys.Count != 0)
            {
                foreach (var key in keys)
                {
                    InformationClass clase1 = organizer.InformationDictionary1[key];
                    CheckListClass clase2 = organizer.CheckListDictionary1[key];

                    GameObject SearchedButtom = SolicitudesInstanciadasBuscar.Find(iten => iten.activeSelf == false);
                    SearchedButtom.SetActive(true);
                    if (SearchedButtom.TryGetComponent(out SlotSolicitud Slot))
                    {
                        Slot.ModificarTextos("PTS: " + clase2.TotalValue.ToString(), key, clase1.NombreCompleto, organizer.VerifyPendings(clase2));
                        Slot.button.onClick.RemoveAllListeners();
                        Slot.button.onClick.AddListener(() =>
                        {
                            ActivarInformacion(key);
                        });
                    }
                }
            }
            else
            {
                PanelBusqueda.textoSinresultados.SetActive(true);
            }
        }
    }

    public void ShowPendientes()
    {
        if (PanelPendientes.gameObject.activeSelf == true)
        {
            foreach (var item in organizer.ProvidePendingApplications())
            {
                InformationClass temporalInformation = organizer.ProvideInformation(item);

                GameObject SearchedButtom = SolicitudesInstanciadasPendientes.Find(iten => iten.activeSelf == false);
                SearchedButtom.SetActive(true);
                if (SearchedButtom.TryGetComponent(out SlotSolicitud Slot))
                {
                    Slot.ModificarTextos("PTS: " + organizer.CheckListDictionary1[item].TotalValue.ToString(), item, temporalInformation.NombreCompleto, organizer.VerifyPendings(organizer.CheckListDictionary1[item]));
                }
                Slot.button.onClick.RemoveAllListeners();
                Slot.button.onClick.AddListener(() =>
                {
                    ActivarInformacion(item);
                });
            }
        }
    }

    public void ShowRequirements(string key)
    {
        List<Requirement> List = organizer.ProvideRequirementsList(key);


        for (int i = 0; i < List.Count; i++)
        {
            string link = organizer.ProvideDocumentLink(key, List[i].TituloDelRequerimiento);

            GameObject SearchedButtom = RequerimientosInstanciados.Find(iten => iten.activeSelf == false);
            SearchedButtom.SetActive(true);
            if (SearchedButtom.TryGetComponent(out RequirementUIControl Slot))
            {
                Slot.ChangeText(List[i].TituloDelRequerimiento);
            }
            Slot.dropdown.onValueChanged.RemoveAllListeners();
            Slot.linkbutton.onClick.RemoveAllListeners();
            if (link != null)
            {
                Slot.linkbutton.interactable = true;
                Slot.linkbutton.onClick.AddListener(() =>
                {
                    Debug.Log("esta es la llave " + key);

                    Application.OpenURL(link);
                });
            }
            else
            {
                Slot.linkbutton.interactable = false;
            }
            Slot.dropdown.value = organizer.ReturnOpcion(List[i].Status);
            Slot.dropdown.onValueChanged.AddListener((Num) =>
            {
                organizer.ActualizeRequirement(key,Slot.text.text,organizer.ReturnNewStatus(Num));
                organizer.ActualizeScore(key);
                PanelInformacion.CambiarTextos(key, organizer.InformationDictionary1[key], organizer.CheckListDictionary1[key]);
            });
        }
    }

    public void DesactivarSolicitudes(List<GameObject> lista)
    {
        for (int i = 0; i < lista.Count; i++)
        {
            lista[i].SetActive(false);
        }
    }

    public void ModificarTextosInicio()
    {
        PanelInicio.ModificarTextos(organizer.InformationDictionary1.Count.ToString(), organizer.CountPendings().ToString(), organizer.CountNewReleases().ToString());
    }

    public IEnumerator ActivarAdvertencia()
    {
        PanelAdvertencia.SetActive(true);

        yield return new WaitForSeconds(3);

        PanelAdvertencia.SetActive(false);
    }
}
