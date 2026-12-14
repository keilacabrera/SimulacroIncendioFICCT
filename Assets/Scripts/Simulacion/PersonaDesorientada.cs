
using UnityEngine;
using UnityEngine.AI;

public class PersonaDesorientada : Interactuable
{
    [Header("Referencias")]
    [SerializeField] ActividadNormalPersona actividadNormal;
    [SerializeField] Transform jugador;

    [Header("Seguimiento")]
    [SerializeField] float distanciaSeguimiento = 0.5f;
    [SerializeField] float intervaloActualizacion = 0.25f;

    [Header("Gestión de simulación")]
    [SerializeField] GestorSimulacion gestor;

    NavMeshAgent agente;

    bool emergenciaIniciada;
    bool siguiendoJugador;
    bool rescatada;

    float tiempoActualizacion;

    public bool FueRescatada => rescatada;

    public override string TextoIndicacion =>
        "E: Ayudar a la persona";

    public override bool PuedeInteractuar =>
        emergenciaIniciada &&
        !siguiendoJugador &&
        !rescatada;

    public override string MotivoBloqueo
    {
        get
        {
            if (rescatada)
                return "Persona rescatada";

            if (siguiendoJugador)
                return "La persona te está siguiendo";

            return "Aún no necesita ayuda";
        }
    }

    void Awake()
    {
        agente = GetComponent<NavMeshAgent>();

        if (actividadNormal == null)
            actividadNormal = GetComponent<ActividadNormalPersona>();
    }

    // Se llama cuando se activa la alarma.
    public void IniciarEmergencia()
    {
        emergenciaIniciada = true;

        if (actividadNormal != null)
            actividadNormal.DetenerActividad();

        if (agente != null && agente.isOnNavMesh)
        {
            agente.isStopped = true;
            agente.ResetPath();
        }
    }

    // Se ejecuta cuando el jugador pulsa E.
    public override void Interactuar()
    {
        if (!PuedeInteractuar)
            return;

        if (jugador == null)
        {
            Debug.LogWarning(
                "No se ha asignado el jugador a PersonaDesorientada."
            );
            return;
        }

        if (!agente.isOnNavMesh)
        {
            Debug.LogWarning(
                "La persona desorientada no está sobre el NavMesh."
            );
            return;
        }

        siguiendoJugador = true;

        agente.stoppingDistance = distanciaSeguimiento;
        agente.isStopped = false;

        tiempoActualizacion = 0f;
    }

    void Update()
    {
        if (!siguiendoJugador || rescatada)
            return;

        if (jugador == null || !agente.isOnNavMesh)
            return;

        tiempoActualizacion += Time.deltaTime;

        if (tiempoActualizacion >= intervaloActualizacion)
        {
            agente.SetDestination(jugador.position);
            tiempoActualizacion = 0f;
        }
    }

    // Detecta cuando la persona entra en la zona segura.
    void OnTriggerEnter(Collider otro)
    {
        if (!siguiendoJugador || rescatada)
            return;

        if (otro.GetComponentInParent<ZonaSegura>() != null)
        {
            rescatada = true;
            siguiendoJugador = false;

            if (agente.isOnNavMesh)
            {
                agente.isStopped = true;
                agente.ResetPath();
            }

            Debug.Log("¡La persona desorientada ha sido rescatada!");

            if (gestor != null)
            {
                gestor.RegistrarRescate();
            }
        }
    }
}
