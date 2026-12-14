
using System.Collections;
using UnityEngine;
using UnityEngine.AI;

public class PreparadorEmergencia : MonoBehaviour
{
    [Header("Ruta peligrosa")]
    [SerializeField] NavMeshObstacle bloqueoRutaPeligrosa;

    [Header("Puerta de emergencia")]
    [SerializeField] Puerta puertaEmergencia;
    [SerializeField] NavMeshObstacle obstaculoPuerta;

    [Header("Puertas de los salones")]
    [SerializeField] Puerta[] puertasSalones;
    [SerializeField] NavMeshObstacle[] obstaculosPuertasSalones;

    [Header("Personas")]
    [SerializeField] PersonaEvacuando[] personas;

    [Header("Persona desorientada")]
    [SerializeField] PersonaDesorientada personaDesorientada;

    bool emergenciaIniciada;

    public void IniciarEmergencia()
    {
        if (emergenciaIniciada)
            return;

        emergenciaIniciada = true;

        // Preparar a la persona desorientada.
        if (personaDesorientada != null)
        {
            personaDesorientada.IniciarEmergencia();
        }

        // Bloquear la ruta peligrosa.
        bloqueoRutaPeligrosa.enabled = true;

        // Abrir automáticamente las puertas de los salones.
        foreach (Puerta puerta in puertasSalones)
        {
            if (puerta != null)
            {
                puerta.AbrirAutomaticamente();
            }
        }

        // Abrir la puerta de emergencia.
        puertaEmergencia.AbrirAutomaticamente();

        StartCoroutine(PrepararEvacuacion());
    }

    IEnumerator PrepararEvacuacion()
    {
        // Esperar a que se abran todas las puertas de los salones.
        yield return new WaitUntil(() =>
        {
            foreach (Puerta puerta in puertasSalones)
            {
                if (puerta != null && !puerta.EstaCompletamenteAbierta)
                    return false;
            }

            return true;
        });

        // Esperar también a que se abra la puerta de emergencia.
        yield return new WaitUntil(
            () => puertaEmergencia.EstaCompletamenteAbierta
        );

        // Retirar el obstáculo de la puerta de emergencia.
        obstaculoPuerta.enabled = false;

        // Iniciar la evacuación.
        foreach (PersonaEvacuando persona in personas)
        {
            if (persona != null)
            {
                persona.Evacuar();
            }
        }
    }
}
