# Project D.O.L.L. · Simulador táctico

Abre el proyecto con Unity 6000.7.0f1. En Project, abre Assets/_Project/Scenes/Missions/Prototype_TacticalCombat.unity y pulsa Play. El tablero aparece en Game durante la ejecución. El objeto TacticalPrototype tiene el componente TacticalHUD. En el Inspector puedes elegir Starting Scenario y Stationary Enemy antes de entrar en Play.

## Pruebas rápidas

Las tres pestañas reinician HP, energía, turnos y posiciones. El modo fijo o móvil se conserva. A es la unidad aliada y E es la enemiga. A comienza seleccionada. El clic derecho suelta la selección y un clic en A la recupera.

| Pestaña | Prueba | Resultado esperado |
|---|---|---|
| Movimiento | Pasa el ratón por las casillas turquesas, pulsa una y usa Deshacer paso. | Ruta numerada de hasta cuatro pasos sin atravesar obstáculos. A vuelve al origen y puede moverse otra vez. |
| Combate | Pulsa Guardia y luego Recuperar en la siguiente ronda. | A recibe 2 de daño. Recupera 2 HP hasta el máximo de 24 y recibe 6, quedando en 18. |
| Habilidades | Cambia Enemigo a fijo y pasa el ratón sobre Pulso. Usa Pulso dos veces en rondas consecutivas. | E está a cuatro casillas, dentro del rango violeta. Baja de 20 a 10 HP y después a 0. A termina con 24 HP. |

## Reglas provisionales

- Se permite un movimiento opcional y una acción por ronda. Atacar, usar habilidades o terminar turno cierra la fase. Solo puedes deshacer el movimiento antes de cerrar la fase.
- Atacar inflige 8 de daño a distancia 1. Haz clic en E o usa Atacar. Las habilidades se activan directamente con sus botones.
- Pulso cuesta 3 EN e inflige 10 de daño a distancia de 1 a 4 contando pasos horizontales y verticales. Puede atravesar obstáculos.
- Guardia cuesta 1 EN y reduce en 4 el daño de la siguiente fase enemiga. Recuperar cuesta 2 EN y restaura hasta 8 HP sin exceder el máximo.
- A recupera 1 EN al comenzar cada nueva ronda, hasta 6 EN. El enemigo móvil avanza hasta tres casillas. Ambos modos enemigos atacan si terminan junto a A.
- Reiniciar repite la prueba actual. Los valores son temporales y se ajustan en Scripts/Turns/TurnManager.cs y Scripts/Combat/Skill.cs dentro de Assets/_Project.

## Desarrollo

Grid/GridManager.cs contiene el mapa lógico de 10 × 10 con origen arriba a la izquierda. Pathfinding/Pathfinding.cs calcula el alcance con búsqueda en anchura. UI/TacticalHUD.cs dibuja fichas temporales mediante IMGUI y recibe el ratón del Input System. No requiere asignar referencias de escena adicionales.

Ejecuta Project DOLL > Run Prototype Checks para comprobar las reglas. Revisa Window > General > Console. Para probar la interfaz usa Play y las tres pruebas rápidas. La escena de prueba es la primera habilitada en File > Build Profiles > Scene List.
