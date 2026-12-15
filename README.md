# Project D.O.L.L. · Prototipo táctico

Abre esta carpeta con Unity 6000.7.0f1. Conserva los paquetes de Packages/manifest.json y packages-lock.json. El proyecto usa URP 2D y el nuevo Input System.

## Primera partida

1. Abre Assets/_Project/Scenes/Missions/Prototype_TacticalCombat.unity en el panel Project.
2. Pulsa Play y abre la pestaña Game. El tablero se dibuja en ejecución. La cámara y la luz provienen de la plantilla.
3. Selecciona A y pulsa una casilla turquesa. El movimiento se confirma al hacer clic. El botón derecho quita la selección sin deshacerlo.
4. Con A seleccionada, pulsa E o Atacar si ambas unidades comparten un borde. Atacar termina el turno. También puedes pulsar Terminar turno para esperar.
5. Para probar una victoria rápida, espera sin moverte hasta que el enemigo esté al lado y ataca tres veces, seleccionando A en cada ronda. Para probar una derrota, sigue esperando.
6. Pulsa Reiniciar combate para volver al estado inicial.

## Dónde modificar el prototipo

Dentro de Assets/_Project/Scripts se encuentran los siguientes componentes.

- Grid/GridManager.cs define el mapa de 10 × 10 y los obstáculos. El origen es la esquina superior izquierda.
- Pathfinding/Pathfinding.cs calcula el alcance y las rutas con búsqueda en anchura. Cada paso ortogonal cuesta un punto.
- Turns/TurnManager.cs define posiciones, HP, daño, movimiento, fases y decisiones del enemigo. Los valores son provisionales.
- UI/TacticalHUD.cs se conecta al objeto TacticalPrototype. Lee Mouse.current y dibuja la interfaz temporal con IMGUI. No requiere referencias del Inspector.
- Units/Unit.cs y Grid/GridCell.cs contienen el estado de las unidades y las coordenadas.

El menú Project DOLL > Run Prototype Checks ejecuta las comprobaciones de lógica. Consulta Window > General > Console para ver el resultado. Para generar una versión de Windows, abre File > Build Profiles, selecciona Windows y revisa que Prototype_TacticalCombat figure como primera escena activa en Scene List antes de pulsar Build.

La interfaz usa fichas temporales. Tilemap, arte definitivo, captura, laboratorio y campaña quedan para etapas posteriores.

