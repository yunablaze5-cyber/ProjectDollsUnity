using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEditor.Tilemaps;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.Tilemaps;
using Object = UnityEngine.Object;

namespace ProjectDoll.Editor
{
    public static class PrototypeSetupEditor
    {
        public const string ScenePath = "Assets/_Project/Scenes/Prototypes/Prototype_TacticalCombat.unity";
        const string Art = "Assets/_Project/Art/Tilesets/";
        const string Units = "Assets/_Project/Prefabs/Units/";
        static string[] Layers => new[] { "Ground", "Terrain", "Decoration", "Obstacles", "Objectives", "Highlights", "Units", "Effects" };
        static string[] Tiles => new[] { "Ground", "Wall", "Forest", "Water", "MoveRange", "AttackRange", "Selection", "Objective", "Extraction" };
        static Color[] Colors => new[] {
            new Color(.43f,.46f,.50f), new Color(.85f,.86f,.88f), new Color(.15f,.55f,.29f),
            new Color(.07f,.42f,.79f), new Color(0,.4f,1,.5f), new Color(1,.1f,.1f,.5f),
            new Color(1,1,0,.5f), new Color(.69f,.25f,.93f), new Color(.08f,.88f,.79f)
        };

        [InitializeOnLoadMethod]
        static void FirstImport()
        {
            if (Application.isBatchMode) return;
            EditorApplication.delayCall += () =>
            {
                if (File.Exists(ScenePath) || EditorApplication.isPlayingOrWillChangePlaymode ||
                    PrefabStageUtility.GetCurrentPrefabStage() != null ||
                    File.Exists("Library/ProjectDollGridInstalled")) return;
                Build();
            };
        }

        [MenuItem("Tools/Project D.O.L.L./Create Tactical Prototype")]
        public static void Create()
        {
            if (EditorApplication.isPlayingOrWillChangePlaymode || PrefabStageUtility.GetCurrentPrefabStage() != null)
            {
                Debug.LogWarning("Exit Play Mode and Prefab Mode before creating the prototype.");
                return;
            }
            if (SceneManager.GetSceneByPath(ScenePath).isLoaded)
            {
                Debug.LogWarning("Save and close the prototype scene before regenerating it.");
                return;
            }
            if (File.Exists(ScenePath) && !EditorUtility.DisplayDialog("Regenerate tactical grid?",
                "Replace only " + ScenePath + "? Manual scene edits will be lost. Existing assets are reused.",
                "Replace scene", "Cancel")) return;
            Build();
            Selection.activeObject = AssetDatabase.LoadAssetAtPath<SceneAsset>(ScenePath);
        }

        public static void BatchCheck()
        {
            if (!File.Exists(ScenePath)) Build();

            GridChecks.ValidateSaved();
        }

        static void Build()
        {
            foreach (var folder in new[] { Art, Units, "Assets/_Project/Scenes/Prototypes", "Assets/_Project/Scripts/Skills", "Assets/_Project/Materials" })
                Directory.CreateDirectory(folder);
            AssetDatabase.Refresh();
            EnsureLayers();
            var original = SceneManager.GetActiveScene();
            var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Additive);
            try
            {
                if (SceneManager.GetActiveScene() != scene) SceneManager.SetActiveScene(scene);
                if (SceneManager.GetActiveScene() != scene) throw new InvalidOperationException("Cannot activate the prototype scene.");
                var sprite = CreateSprite();
                var tiles = CreateTiles(sprite);
                var material = Unlit();
                CreatePalette(tiles);
                var camera = Child("Main Camera").AddComponent<Camera>();
                camera.tag = "MainCamera";
                camera.transform.position = new Vector3(5,5,-10);
                camera.orthographic = true;
                camera.orthographicSize = 6;
                camera.clearFlags = CameraClearFlags.SolidColor;
                camera.backgroundColor = new Color(.10f,.11f,.13f);
                var grid = Child("Grid").AddComponent<Grid>();
                grid.cellLayout = GridLayout.CellLayout.Rectangle;
                grid.cellSize = new Vector3(1,1,0);
                grid.cellGap = Vector3.zero;
                grid.cellSwizzle = GridLayout.CellSwizzle.XYZ;
                var maps = new Dictionary<string,Tilemap>();
                foreach (string name in new[] { "Ground","Terrain","Decoration","Obstacles","Highlight","Objectives" })
                {
                    var obj = Child(name, grid.transform);
                    maps[name] = obj.AddComponent<Tilemap>();
                    var renderer = obj.AddComponent<TilemapRenderer>();
                    renderer.sharedMaterial = material;
                    renderer.sortingLayerName = name == "Highlight" ? "Highlights" : name;
                }

                for (int y = 0; y < 10; y++)
                for (int x = 0; x < 10; x++)
                {
                    var p = new Vector3Int(x,y,0);
                    maps["Ground"].SetTile(p, tiles["Ground"]);
                    if ((x == 4 && y >= 3 && y <= 6) || (x == 7 && y >= 7 && y <= 8))
                        maps["Obstacles"].SetTile(p, tiles["Wall"]);
                    if (x >= 6 && x <= 7 && y >= 1 && y <= 3)
                        maps["Terrain"].SetTile(p, tiles["Forest"]);
                }
                var systems = Child("Systems").transform;
                var manager = Child("GridManager",systems).AddComponent<GridManager>();
                manager.Configure(grid, maps["Ground"], maps["Obstacles"]);
                Child("GridSelection",systems).AddComponent<GridSelection>().Configure(camera, manager, maps["Highlight"], tiles["Selection"]);
                var units = Child("Units").transform;
                AddUnit(units, "Test_Player", new Color(.12f,.38f,1), sprite, material, grid.GetCellCenterWorld(new Vector3Int(1,2,0)));
                AddUnit(units, "Test_Enemy", new Color(1,.15f,.16f), sprite, material, grid.GetCellCenterWorld(new Vector3Int(8,7,0)));
                GridChecks.Validate(scene);
                if (!EditorSceneManager.SaveScene(scene, ScenePath)) throw new IOException("Cannot save " + ScenePath);
                File.WriteAllText("Library/ProjectDollGridInstalled", ScenePath);
                Debug.Log("Tactical grid ready: " + ScenePath);
            }
            finally
            {
                if (original.isLoaded && original != SceneManager.GetActiveScene()) SceneManager.SetActiveScene(original);
                EditorSceneManager.CloseScene(scene,true);
            }
        }

        static GameObject Child(string name, Transform parent = null)
        {
            var obj = new GameObject(name);
            if (parent) obj.transform.SetParent(parent,false);
            return obj;
        }

        static void EnsureLayers()
        {
            var tags = new SerializedObject(AssetDatabase.LoadAllAssetsAtPath("ProjectSettings/TagManager.asset")[0]);
            var layers = tags.FindProperty("m_SortingLayers");
            var names = new HashSet<string>();
            var ids = new HashSet<int>();
            for (int i = 0; i < layers.arraySize; i++)
            {
                var item = layers.GetArrayElementAtIndex(i);
                names.Add(item.FindPropertyRelative("name").stringValue);
                ids.Add(item.FindPropertyRelative("uniqueID").intValue);
            }
            for (int i = 0; i < Layers.Length; i++)
            {
                if (names.Contains(Layers[i])) continue;
                int id = 1054000001 + i;
                while (!ids.Add(id)) id++;
                int index = layers.arraySize++;
                var item = layers.GetArrayElementAtIndex(index);
                item.FindPropertyRelative("name").stringValue = Layers[i];
                item.FindPropertyRelative("uniqueID").intValue = id;
                item.FindPropertyRelative("locked").boolValue = false;
            }
            if (tags.ApplyModifiedPropertiesWithoutUndo()) AssetDatabase.SaveAssetIfDirty(tags.targetObject);
        }

        static Sprite CreateSprite()
        {
            const string path = Art + "PrototypeSquare.png";
            if (!File.Exists(path))
            {
                var texture = new Texture2D(64,64,TextureFormat.RGBA32,false);
                for (int y = 0; y < 64; y++)
                for (int x = 0; x < 64; x++)
                    texture.SetPixel(x,y,x == 0 || x == 63 || y == 0 || y == 63 ? new Color(.77f,.77f,.77f) : Color.white);
                texture.Apply();
                File.WriteAllBytes(path,texture.EncodeToPNG());
                Object.DestroyImmediate(texture);
                AssetDatabase.ImportAsset(path,ImportAssetOptions.ForceSynchronousImport);
            }
            var importer = (TextureImporter)AssetImporter.GetAtPath(path);
            if (importer.textureType != TextureImporterType.Sprite || importer.spriteImportMode != SpriteImportMode.Single ||
                importer.spritePixelsPerUnit != 64 || importer.filterMode != FilterMode.Point || importer.mipmapEnabled ||
                importer.textureCompression != TextureImporterCompression.Uncompressed)
            {
                importer.textureType = TextureImporterType.Sprite;
                importer.spriteImportMode = SpriteImportMode.Single;
                importer.spritePixelsPerUnit = 64;
                importer.filterMode = FilterMode.Point;
                importer.textureCompression = TextureImporterCompression.Uncompressed;
                importer.mipmapEnabled = false;
                importer.SaveAndReimport();
            }
            var sprite = AssetDatabase.LoadAssetAtPath<Sprite>(path);
            if (!sprite) throw new IOException("Missing imported sprite: " + path);
            return sprite;
        }

        static Material Unlit()
        {
            const string path = "Assets/_Project/Materials/PrototypeUnlit.mat";
            var material = AssetDatabase.LoadAssetAtPath<Material>(path);
            if (material) return material;
            if (File.Exists(path)) throw new IOException(path);
            var shader = Shader.Find("Universal Render Pipeline/2D/Sprite-Unlit-Default");
            if (!shader) throw new InvalidOperationException("Missing URP 2D sprite shader.");
            material = new Material(shader);
            AssetDatabase.CreateAsset(material,path);
            return material;
        }

        static Dictionary<string,Tile> CreateTiles(Sprite sprite)
        {
            var result = new Dictionary<string,Tile>();
            for (int i = 0; i < Tiles.Length; i++)
            {
                string path = Art + "Tile_" + Tiles[i] + ".asset";
                var tile = AssetDatabase.LoadAssetAtPath<Tile>(path);
                if (!tile)
                {
                    if (File.Exists(path)) throw new IOException(path);
                    tile = ScriptableObject.CreateInstance<Tile>();
                    tile.sprite = sprite;
                    tile.color = Colors[i];
                    tile.colliderType = Tile.ColliderType.None;
                    AssetDatabase.CreateAsset(tile,path);
                }
                result.Add(Tiles[i],tile);
            }
            return result;
        }

        static void CreatePalette(Dictionary<string,Tile> tiles)
        {
            const string path = Art + "PrototypePalette.prefab";
            if (File.Exists(path)) return;
            var palette = GridPaletteUtility.CreateNewPalette(Art.TrimEnd('/'), "PrototypePalette",
                GridLayout.CellLayout.Rectangle, GridPalette.CellSizing.Manual, new Vector3(1,1,0), GridLayout.CellSwizzle.XYZ);
            if (!palette) throw new IOException(path);
            using (var scope = new PrefabUtility.EditPrefabContentsScope(path))
            {
                var map = scope.prefabContentsRoot.GetComponentInChildren<Tilemap>();
                for (int i = 0; i < Tiles.Length; i++) map.SetTile(new Vector3Int(i%3,-i/3,0), tiles[Tiles[i]]);
            }
        }

        static void AddUnit(Transform parent, string name, Color color, Sprite sprite, Material material, Vector3 position)
        {
            string path = Units + name + ".prefab";
            var prefab = AssetDatabase.LoadAssetAtPath<GameObject>(path);
            if (!prefab)
            {
                if (File.Exists(path)) throw new IOException(path);
                var unit = Child(name);
                var renderer = unit.AddComponent<SpriteRenderer>();
                renderer.sprite = sprite;
                renderer.color = color;
                renderer.sharedMaterial = material;
                renderer.sortingLayerName = "Units";
                unit.transform.localScale = new Vector3(.75f,.75f,1);
                prefab = PrefabUtility.SaveAsPrefabAsset(unit,path);
                Object.DestroyImmediate(unit);
            }
            var instance = (GameObject)PrefabUtility.InstantiatePrefab(prefab,parent);
            instance.transform.position = position;
            PrefabUtility.RecordPrefabInstancePropertyModifications(instance.transform);
        }
    }
}
