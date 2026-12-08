using System;
using System.IO;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace NightWatch
{
    internal static class SetupPrototype
    {
        private const string ScenePath = "Assets/Scenes/HallPrototype.unity";

        [MenuItem("NightWatch/Abrir prototipo do hall")]
        public static void OpenPrototype()
        {
            if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;

            if (File.Exists(ScenePath))
                EditorSceneManager.OpenScene(ScenePath);
            else
                Generate();
        }

        public static void Generate()
        {
            AssetDatabase.Refresh();
            Texture2D idle = ImportTexture("Assets/Art/Caio/caio-repouso-atual.png", false);
            Texture2D walk = ImportTexture("Assets/Art/Caio/caio-caminhada-atual.png", false);
            const string hall = "Assets/Art/Hall/hall-map.png";
            ImportTexture(hall, true);
            Sprite hallSprite = AssetDatabase.LoadAssetAtPath<Sprite>(hall);
            if (hallSprite == null) throw new InvalidOperationException("Sprite do hall ausente.");

            var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene);
            var background = new GameObject("Hall").AddComponent<SpriteRenderer>();
            background.sprite = hallSprite;
            background.sortingOrder = -10;
            float width = hallSprite.bounds.size.x;
            float height = hallSprite.bounds.size.y;

            var camera = new GameObject("Main Camera").AddComponent<Camera>();
            camera.tag = "MainCamera";
            camera.orthographic = true;
            camera.orthographicSize = height * 0.58f;
            camera.backgroundColor = Color.black;
            camera.clearFlags = CameraClearFlags.SolidColor;
            camera.transform.position = new Vector3(0f, 0f, -10f);

            var caio = new GameObject("Caio");
            caio.transform.position = new Vector3(0f, -height * 0.15f);
            caio.AddComponent<SpriteRenderer>();
            var body = caio.AddComponent<Rigidbody2D>();
            body.gravityScale = 0f;
            body.freezeRotation = true;
            body.interpolation = RigidbodyInterpolation2D.Interpolate;
            caio.AddComponent<BoxCollider2D>().size = new Vector2(0.38f, 0.22f);
            caio.AddComponent<CaioController>().SetSheets(idle, walk);

            var walls = new GameObject("Colisoes");
            float halfWidth = width * 0.4f;
            float floor = -height * 0.42f;
            float back = height * 0.01f;
            float centerY = (floor + back) * 0.5f;
            AddWall(walls.transform, "Esquerda", new Vector2(-halfWidth, centerY), new Vector2(0.3f, height));
            AddWall(walls.transform, "Direita", new Vector2(halfWidth, centerY), new Vector2(0.3f, height));
            AddWall(walls.transform, "Frente", new Vector2(0f, floor), new Vector2(width, 0.3f));
            AddWall(walls.transform, "Fundo", new Vector2(0f, back), new Vector2(width, 0.3f));

            Directory.CreateDirectory("Assets/Scenes");
            if (!EditorSceneManager.SaveScene(scene, ScenePath))
                throw new InvalidOperationException("Falha ao salvar a cena do hall.");
            EditorBuildSettings.scenes = new[] { new EditorBuildSettingsScene(ScenePath, true) };
            AssetDatabase.SaveAssets();
        }

        private static void AddWall(Transform parent, string name, Vector2 position, Vector2 size)
        {
            var wall = new GameObject(name);
            wall.transform.SetParent(parent);
            wall.transform.position = position;
            wall.AddComponent<BoxCollider2D>().size = size;
        }

        private static Texture2D ImportTexture(string path, bool asSprite)
        {
            var importer = AssetImporter.GetAtPath(path) as TextureImporter;
            if (importer == null) throw new FileNotFoundException(path);
            importer.textureType = asSprite ? TextureImporterType.Sprite : TextureImporterType.Default;
            if (asSprite) importer.spriteImportMode = SpriteImportMode.Single;
            importer.spritePixelsPerUnit = 112f;
            importer.npotScale = TextureImporterNPOTScale.None;
            importer.maxTextureSize = 8192;
            importer.mipmapEnabled = false;
            importer.textureCompression = TextureImporterCompression.Uncompressed;
            importer.filterMode = FilterMode.Point;
            importer.SaveAndReimport();
            return AssetDatabase.LoadAssetAtPath<Texture2D>(path);
        }
    }
}
