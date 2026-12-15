using System;
using System.Collections.Generic;
using System.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.Tilemaps;

namespace ProjectDoll.Editor
{
    public static class GridChecks
    {
        static void Require(bool ok, string message)
        {
            if (!ok) throw new InvalidOperationException("Grid check failed: " + message);
        }

        static HashSet<Vector2Int> Walls => new HashSet<Vector2Int> {
            new Vector2Int(4,3), new Vector2Int(4,4), new Vector2Int(4,5),
            new Vector2Int(4,6), new Vector2Int(7,7), new Vector2Int(7,8)
        };

        public static void CheckLogic()
        {
            var walls = Walls;
            var cells = new Dictionary<Vector2Int, GridCell>();
            GridManager.Populate(cells,10,10,p => true,walls.Contains);
            Require(cells.Count == 100 && cells.Values.Count(c => c.IsWalkable) == 94, "walkable count");
            foreach (var pair in cells)
                Require(pair.Key == pair.Value.Position && pair.Value.MovementCost == 1 &&
                    pair.Value.IsWalkable != walls.Contains(pair.Key), "cell state");
            GridManager.Populate(cells,2,1,p => p.x == 1,p => false);
            Require(cells.Count == 2 && !cells[Vector2Int.zero].IsWalkable && cells[Vector2Int.right].IsWalkable, "missing ground and regeneration");
        }

        [MenuItem("Tools/Project D.O.L.L./Validate Tactical Prototype")]
        public static void ValidateSaved()
        {
            if (EditorApplication.isPlayingOrWillChangePlaymode) throw new InvalidOperationException("Exit Play Mode first.");
            var path = PrototypeSetupEditor.ScenePath;
            if (SceneManager.GetSceneByPath(path).isLoaded)
                throw new InvalidOperationException("Close the prototype before checking the saved scene.");
            var scene = EditorSceneManager.OpenScene(path, OpenSceneMode.Additive);
            try { Validate(scene); }
            finally { EditorSceneManager.CloseScene(scene,true); }
        }

        static int Count(Tilemap map) => map.GetTilesBlock(map.cellBounds).Count(tile => tile != null);

        public static void Validate(Scene scene)
        {
            CheckLogic();
            var walls = Walls;
            var roots = scene.GetRootGameObjects().ToDictionary(go => go.name);
            var maps = roots["Grid"].GetComponentsInChildren<Tilemap>().ToDictionary(m => m.name);
            Require(roots.Count == 4 && maps.Count == 6 && Count(maps["Ground"]) == 100 &&
                Count(maps["Obstacles"]) == 6 && Count(maps["Terrain"]) == 6, "hierarchy and tile counts");
            var camera = roots["Main Camera"].GetComponent<Camera>();
            Require(camera.orthographic && camera.orthographicSize == 6 && camera.CompareTag("MainCamera") &&
                camera.transform.position == new Vector3(5,5,-10), "camera");
            foreach (var name in new[] {"Ground","Terrain","Decoration","Obstacles","Highlight","Objectives"})
            {
                var renderer = maps[name].GetComponent<TilemapRenderer>();
                Require(renderer.sharedMaterial && renderer.sortingLayerName == (name == "Highlight" ? "Highlights" : name), name);
            }
            var systems = roots["Systems"].transform;
            var manager = systems.Find("GridManager").GetComponent<GridManager>();
            var input = systems.Find("GridSelection").GetComponent<GridSelection>();
            Require(input.Ready && systems.childCount == 2, "input references");
            manager.GenerateGrid();
            Require(manager.Count == 100 && !manager.IsWalkable(new Vector2Int(-1,0)) &&
                manager.GetCell(new Vector2Int(10,0)) == null, "bounds");
            for (int y = 0; y < 10; y++)
            for (int x = 0; x < 10; x++)
            {
                var p = new Vector2Int(x,y);
                var center = new Vector3(x+.5f,y+.5f,0);
                Require(manager.GetGridPosition(center) == p && manager.GetWorldPosition(p) == center, "cell center");
                Require(manager.IsWalkable(p) != walls.Contains(p), "wall layout");
                Require(maps["Terrain"].HasTile((Vector3Int)p) == ((x == 6 || x == 7) && y >= 1 && y <= 3), "forest");
            }
            var units = roots["Units"].transform;
            Require(units.childCount == 2, "unit count");
            CheckUnit(units.Find("Test_Player"),new Vector3(1.5f,2.5f,0));
            CheckUnit(units.Find("Test_Enemy"),new Vector3(8.5f,7.5f,0));
            var overlay = maps["Highlight"];
            input.SelectRay(new Ray(new Vector3(1.5f,2.5f,-10), Vector3.forward));
            Require(input.Selected.IsWalkable && overlay.HasTile(new Vector3Int(1,2,0)), "ground selection");
            input.SelectRay(new Ray(new Vector3(4.5f,3.5f,-10),Vector3.forward));
            Require(!input.Selected.IsWalkable && Count(overlay) == 1 && overlay.HasTile(new Vector3Int(4,3,0)), "wall selection");
            input.SelectRay(new Ray(new Vector3(-1,2,-10),Vector3.forward));
            Require(!input.Selected.IsWalkable, "outside click");
            input.ClearSelection();
            Require(input.Selected == null && Count(overlay) == 0, "clear selection");
            Debug.Log("Tactical grid checks passed.");
        }

        static void CheckUnit(Transform unit, Vector3 center)
        {
            var renderer = unit.GetComponent<SpriteRenderer>();
            Require(renderer.sprite && renderer.sortingLayerName == "Units" && unit.position == center &&
                unit.localScale == new Vector3(.75f,.75f,1), unit.name);
        }
    }
}
