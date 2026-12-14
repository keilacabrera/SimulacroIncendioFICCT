# Simulacro de evacuación en Unity 6
Proyecto completo del tutorial en video «Simulacro de evacuación en Unity 6, paso a paso». Es un simulacro jugable en primera persona: suena la alarma, la ruta principal se llena de fuego y humo, y hay que salir por la puerta de emergencia hasta el punto de encuentro antes de que se acabe el tiempo.

## Contenido
- Un edificio de dos plantas, armado con ProBuilder y prefabs.
- Un jugador en primera persona con Character Controller y el Input System.
- Objetos que se usan con la tecla E: puertas con bisagra  y un pulsador de alarma.
- Una máquina de estados (Inicio, Normal, Emergencia, Éxito y Fracaso) con reloj, objetivos, penalizaciones y pantalla de resultados.
- Una ruta bloqueada con humo y fuego, y una zona segura.
- Un letrero que late con un Shader Graph, luces rojas de emergencia, posproceso con Volumen y una sirena.
- Personas que evacúa solas con NavMesh.

## Requisitos

Unity 6000.4.9f1 (Unity 6.4) desde Unity Hub.
Los paquetes (URP 17.4, ProBuilder 6.0.9, AI Navigation 2.0.12, Input System 1.19) se descargan solos al abrir el proyecto.

## Cómo abrirlo
Clonar el repositorio o descargarlo como ZIP.
En Unity Hub, elige Add › Add project from disk y selecciona la carpeta.
Abre la escena Assets/Scenes/Escenario.unity y pulsa Play.

## Controles
Tecla | Acción
|---|---|
W, A, S, D | Caminar
Ratón | Mirar
Shift | Correr
E | Usar puertas, interruptor y alarma
Enter | Empezar el simulacro
R | Reiniciar
Esc | En el editor suelta el ratón; en el ejecutable cierra el programa

## Cómo se juega
- Pulsa Enter en la pantalla de bienvenida.
- Busca el pulsador rojo en la sala 1 y úsalo con E: suena la alarma y empieza a correr el reloj de 60 segundos.
- La salida por las escaleras queda bloqueada con humo y fuego. Sal por la puerta de emergencia de la pared sur.
- Llega a la zona verde del patio. Entrar al humo resta 20 puntos y llegar después de 30 segundos resta 10.

## Dónde está cada cosa
Carpeta | Contenido
|---|---|
Assets/Scripts | Movimiento del jugador y límite del escenario
Assets/Scripts/Interaccion | Contrato de interacción, rayo del jugador, puerta, interruptor y letrero
Assets/Scripts/Simulacion | Estados del simulacro, alarma, objetivos, humo, zona segura y resultados
Assets/Scripts/Ambiente | Luces de emergencia y la persona que evacúa
Assets/Materiales | Materiales y el Shader Graph SG_Senal
Assets/Prefabs | Piso, paredes, puerta, interruptor y letrero

## Demostración del proyecto

Video de demostración de la simulación de evacuación:

[Ver demostración](https://drive.google.com/file/d/1sgj_NHnmDx53ZysLrS6TZtgQMe7uuQ4U/view?usp=drive_link)