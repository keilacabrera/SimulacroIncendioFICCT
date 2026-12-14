
using System.Collections;
using UnityEngine;
using UnityEngine.AI;

public class ActividadNormalPersona : MonoBehaviour
{
    [Header("Puntos de actividad")]
    [SerializeField] Transform[] puntosActividad;

    [Header("Tiempo de espera")]
    [SerializeField] float esperaMinima = 2f;
    [SerializeField] float esperaMaxima = 6f;

    NavMeshAgent agente;
    Coroutine rutina;
    bool actividadActiva;

    void Awake()
    {
        agente = GetComponent<NavMeshAgent>();
    }

    public void IniciarActividad()
    {
        if (actividadActiva)
            return;

        actividadActiva = true;
        rutina = StartCoroutine(RutinaActividad());
    }

    public void DetenerActividad()
    {
        actividadActiva = false;

        if (rutina != null)
        {
            StopCoroutine(rutina);
            rutina = null;
        }

        if (agente != null && agente.isOnNavMesh)
        {
            agente.ResetPath();
        }
    }

    IEnumerator RutinaActividad()
    {
        while (actividadActiva)
        {
            if (puntosActividad.Length == 0)
                yield break;

            Transform destino = puntosActividad[
                Random.Range(0, puntosActividad.Length)
            ];

            NavMeshPath camino = new NavMeshPath();

            bool caminoValido = NavMesh.CalculatePath(
                transform.position,
                destino.position,
                agente.areaMask,
                camino
            );

            if (caminoValido &&
                camino.status == NavMeshPathStatus.PathComplete)
            {
                agente.SetDestination(destino.position);

                // Esperar hasta llegar al destino.
                while (actividadActiva &&
                       (agente.pathPending ||
                        agente.remainingDistance > agente.stoppingDistance))
                {
                    yield return null;
                }
            }

            if (!actividadActiva)
                yield break;

            // Permanecer quieta durante un tiempo aleatorio.
            float espera = Random.Range(
                esperaMinima,
                esperaMaxima
            );

            yield return new WaitForSeconds(espera);
        }
    }
}
