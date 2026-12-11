// using UnityEngine;

// public class NewMonoBehaviourScript : MonoBehaviour
// {
//     // Start is called once before the first execution of Update after the MonoBehaviour is created
//     void Start()
//     {
        
//     }

//     // Update is called once per frame
//     void Update()
//     {
        
//     }
// }

// Contrato: todo lo que el jugador puede usar con la tecla E cumple estas cuatro reglas.
public interface IInteractuable
{
    string TextoIndicacion { get;} // Lo que se mueve en pantalla, por ejemplo "E: Usar interruptor".
    bool PuedeInteractuar { get;} // false mientras el objeto esta bloqueado.
    string MotivoBloqueo { get;} // Lo que se lee si esta bloqueado.
    void Interactuar();         // Lo que pasa cuando el jugador pulsa E.
}
