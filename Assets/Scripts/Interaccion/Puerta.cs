
using UnityEngine;

public class Puerta : Interactuable
{
    [SerializeField] bool bloqueada = true;
    [SerializeField] float anguloAbierta = 90f;
    [SerializeField] float velocidad = 120f;

    bool abierta;
    bool aperturaAutomatica;

    Quaternion rotacionCerrada;
    Quaternion rotacionAbierta;

    // Indica si la puerta terminó de abrirse.
    public bool EstaCompletamenteAbierta =>
        abierta &&
        Quaternion.Angle(transform.localRotation, rotacionAbierta) < 0.5f;

    void Awake()
    {
        rotacionCerrada = transform.localRotation;

        rotacionAbierta = rotacionCerrada *
            Quaternion.Euler(0f, anguloAbierta, 0f);
    }

    public override string TextoIndicacion =>
        abierta ? "E: Cerrar puerta" : "E: Abrir puerta";

    public override bool PuedeInteractuar =>
        !bloqueada && !aperturaAutomatica;

    public override void Interactuar()
    {
        abierta = !abierta;
    }

    // Desbloqueo normal.
    public void Desbloquear()
    {
        bloqueada = false;
    }

    // Desbloquea y abre automáticamente durante la emergencia.
    public void AbrirAutomaticamente()
    {
        bloqueada = false;
        abierta = true;
        aperturaAutomatica = true;
    }

    void Update()
    {
        Quaternion objetivo = abierta
            ? rotacionAbierta
            : rotacionCerrada;

        transform.localRotation = Quaternion.RotateTowards(
            transform.localRotation,
            objetivo,
            velocidad * Time.deltaTime
        );
    }
}
