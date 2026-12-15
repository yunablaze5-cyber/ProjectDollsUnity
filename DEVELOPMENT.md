# Project D.O.L.L. · Grid Foundation

## Entorno

Abre la carpeta Project Doll desde Unity Hub con la versión instalada 6000.7.0f1. La configuración se mantiene en ProjectSettings y los paquetes en Packages/manifest.json y Packages/packages-lock.json. Se conserva el editor existente sin migrarlo a otra versión.

| Dependencia | Versión del proyecto |
|---|---|
| Universal RP con Renderer 2D | 17.7.0 |
| 2D Sprite | 1.0.0 |
| 2D Tilemap Editor | 1.0.0 |
| Input System | 6.7.0 |
| Unity UI con TextMeshPro | 2.7.0 |
| Test Framework | 1.9.0 |

Active Input Handling está en Input System Package. Los Tilemaps y los sprites usan el material PrototypeUnlit de URP. No necesitan Global Light 2D. La escena de cuadrícula no utiliza una interfaz de combate.

## Abrir y generar

1. Sal de Play Mode y de Prefab Mode. Usa Assets > Refresh y deja que Unity termine de compilar.
2. En la primera importación, PrototypeSetupEditor intenta generar la escena si falta. Conserva la escena activa. Si el archivo no aparece, ejecuta Tools > Project D.O.L.L. > Create Tactical Prototype.
3. Abre Assets/_Project/Scenes/Prototypes/Prototype_TacticalCombat.unity. Elige una vista Game de 16:9 y pulsa Play.
4. Abre Window > General > Console. Comprueba el mensaje «Grid generated: 100 cells.».

Para regenerar, guarda tus modificaciones y abre otra escena. El menú solicita confirmación antes de reemplazar la escena de Prototypes. La reconstrucción reutiliza los recursos existentes. Haz una copia de la escena antes de aceptar si deseas mantener variaciones manuales. El generador no modifica el orden de compilación.

## Dos escenas con funciones diferentes

- Scenes/Prototypes contiene la cuadrícula de Unity. El origen (0,0) está abajo a la izquierda. Hay 100 celdas con suelo, 6 muros, 6 bosques transitables y dos fichas en (1,2) y (8,7). Las fichas todavía no ocupan celdas lógicas.
- Scenes/Missions conserva el simulador anterior de movimiento, combate, energía y habilidades descrito en README.md. Usa SandboxBoard y su propia representación IMGUI. Sigue en la lista de compilación. Evita cargar ambas escenas juntas. Cuando prepares una compilación, elige una sola de las dos escenas homónimas.

## Estructura bajo Assets/_Project

- Scripts/Grid contiene GridCell, GridManager, GridSelection y SandboxBoard. La identidad de GridCell depende de la posición para que el buscador de rutas siga encontrando coordenadas equivalentes.
- Scripts/Pathfinding, Units, Turns, Combat y UI mantienen las reglas y la interfaz del simulador anterior. Scripts/Skills queda disponible para las habilidades configurables.
- Art/Tilesets recibe PrototypeSquare.png, nueve Tile y PrototypePalette. Prefabs/Units recibe Test_Player y Test_Enemy. Materials recibe PrototypeUnlit.
- Editor contiene la creación y las validaciones. Data queda reservado para definiciones reutilizables. El estado de las partidas debe mantenerse separado.
- Audio, Animations, Settings, Shaders y Tests conservan su estructura. Los recursos de la plantilla permanecen fuera de _Project.

## Editar el mapa

En Grid, pinta el suelo en Ground y los muros en Obstacles desde Window > 2D > Tile Palette. La paleta PrototypePalette también incluye bosque, agua, indicadores, objetivo y extracción. Terrain es visual y Decoration no altera el movimiento. Highlight se reserva para la selección y Objectives para los marcadores de misión.

En Systems/GridManager, Width y Height delimitan el mapa. La lógica lee las dos capas al iniciar la escena. Una celda sin suelo o con muro es intransitable. Cambiar el dibujo durante Play requiere volver a llamar a GenerateGrid. El coste base es 1. Las pruebas de referencia esperan el diseño original de 10 × 10.

## Controles y pruebas

- Haz clic en (1,2). Debe verse un borde amarillo bajo la ficha azul y el mensaje «Selected: (1, 2) | Walkable: True | Cost: 1».
- Haz clic en (4,3). El indicador anterior desaparece y el nuevo mensaje debe contener «Walkable: False».
- Haz clic fuera del mapa. La selección se conserva. El botón derecho la limpia.
- Comprueba la ficha roja en (8,7), las seis paredes claras y el bosque al sureste.
- Fuera de Play y con la escena cerrada, ejecuta Tools > Project D.O.L.L. > Validate Tactical Prototype. GridChecks abre la escena guardada de forma aditiva, comprueba su jerarquía, coordenadas, fichas y selección con rayos simulados y la cierra sin guardar.
- Para el simulador previo, ejecuta Project DOLL > Run Prototype Checks.
- Con el proyecto cerrado y una licencia disponible, Unity admite la ejecución de la validación mediante los argumentos -batchmode -nographics -projectPath "<ruta absoluta del proyecto>" -executeMethod ProjectDoll.Editor.PrototypeSetupEditor.BatchCheck -quit -logFile "<ruta de registro>". La prueba genera la escena si falta y vuelve a abrir el archivo guardado.

## Próximo hito

Conectar las fichas de la nueva escena a datos de unidad y ocupación de celdas. Después, adaptar el BFS existente para que consulte GridManager y muestre el alcance en Highlight. Los costes variables, habilidades configurables, captura, campaña y progresión quedan para hitos posteriores.
