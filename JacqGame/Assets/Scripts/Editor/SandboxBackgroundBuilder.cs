using System;
using JacqGame.Levels;
using JacqGame.CameraSystem;
using JacqGame.Player;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace JacqGame.EditorTools
{
    public static class SandboxBackgroundBuilder
    {
        public const string ImagePath = "Assets/Sprites/Art/Vila Imperial em Flor de Cerejeira.png";
        // The source has a continuous grass surface at row 614 measured from its top.
        private const float GrassSurfaceRow = 614f;
        private const float BackgroundScale = 2.1f;
        public const float CameraSize = 6.5f;

        [MenuItem("JacqGame/Sandbox/Apply Village Background")]
        public static void Apply()
        {
            if (EditorApplication.isPlayingOrWillChangePlaymode ||
                !EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;
            EditorSceneManager.OpenScene(SandboxSceneBuilder.ScenePath);
            AssetDatabase.ImportAsset(ImagePath);
            var importer = AssetImporter.GetAtPath(ImagePath) as TextureImporter;
            if (importer == null) throw new InvalidOperationException("Village background was not found at " + ImagePath);
            importer.textureType = TextureImporterType.Sprite;
            importer.spriteImportMode = SpriteImportMode.Single;
            importer.spritePixelsPerUnit = 100;
            var textureSettings = new TextureImporterSettings();
            importer.ReadTextureSettings(textureSettings);
            textureSettings.spriteMeshType = SpriteMeshType.FullRect;
            importer.SetTextureSettings(textureSettings);
            importer.filterMode = FilterMode.Point;
            importer.textureCompression = TextureImporterCompression.Uncompressed;
            importer.mipmapEnabled = false;
            importer.npotScale = TextureImporterNPOTScale.None;
            importer.maxTextureSize = 4096;
            importer.wrapMode = TextureWrapMode.Clamp;
            importer.SaveAndReimport();
            var sprite = AssetDatabase.LoadAssetAtPath<Sprite>(ImagePath);
            var flow = UnityEngine.Object.FindAnyObjectByType<LevelFlowController>();
            if (sprite == null || flow == null) throw new InvalidOperationException("Sandbox sprite or level context is missing.");
            var camera = Camera.main;
            var follow = camera != null ? camera.GetComponent<CameraFollow2D>() : null;
            if (camera == null || follow == null || !camera.orthographic)
                throw new InvalidOperationException("Sandbox requires its existing orthographic follow camera.");
            var floors = new Collider2D[3];
            string[] floorNames = { "Ground Left", "Ground Right", "Chase test ground" };
            for (int i = 0; i < floors.Length; i++)
            {
                var floor = GameObject.Find(floorNames[i]);
                if (floor == null || !floor.TryGetComponent(out floors[i]) || !floors[i].enabled)
                    throw new InvalidOperationException("Missing physical floor: " + floorNames[i]);
            }
            float groundY = floors[0].bounds.max.y;
            foreach (var floor in floors)
                if (Mathf.Abs(floor.bounds.max.y - groundY) > 0.01f)
                    throw new InvalidOperationException("Main floor sections must share a common surface height.");
            // Keep the ground low in frame, allow upward tracking for the test platforms,
            // and clamp all viewport edges inside the illustration.
            Rect area = new Rect(-9.7f, groundY - 2.2f, 45.4f, 14.9f);
            var environment = GameObject.Find("Environment");
            if (environment == null) environment = new GameObject("Environment");
            var background = environment.transform.Find("Background");
            if (background == null)
            {
                background = new GameObject("Background").transform;
                background.SetParent(environment.transform, false);
            }
            var village = background.Find("Background_Village");
            if (village == null)
            {
                village = new GameObject("Background_Village").transform;
                village.SetParent(background, false);
            }
            float scale = BackgroundScale;
            float grassLocalY = sprite.bounds.min.y +
                (sprite.rect.height - GrassSurfaceRow) / sprite.rect.height * sprite.bounds.size.y;
            village.position = new Vector3(13f, groundY - grassLocalY * scale, 5);
            village.rotation = Quaternion.identity;
            Vector3 parentScale = background.lossyScale;
            village.localScale = new Vector3(scale / parentScale.x, scale / parentScale.y, 1);
            var renderer = village.GetComponent<SpriteRenderer>();
            if (renderer == null) renderer = village.gameObject.AddComponent<SpriteRenderer>();
            renderer.sprite = sprite;
            renderer.color = Color.white;
            renderer.sortingLayerName = "Default";
            renderer.sortingOrder = -1000;
            if ((camera.cullingMask & (1 << village.gameObject.layer)) == 0)
                throw new InvalidOperationException("Main Camera must render the background's layer in orthographic mode.");
            if (renderer.bounds.min.x > area.xMin || renderer.bounds.max.x < area.xMax ||
                renderer.bounds.min.y > area.yMin + 0.001f || renderer.bounds.max.y < area.yMax - 0.001f)
                throw new InvalidOperationException("Background does not cover the configured camera bounds.");
            foreach (var floor in floors)
                floor.GetComponent<SpriteRenderer>().enabled = false;

            var player = UnityEngine.Object.FindAnyObjectByType<PlayerController2D>();
            var flowData = new SerializedObject(flow);
            var spawn = flowData.FindProperty("initialSpawn").objectReferenceValue as Transform;
            if (player == null || spawn == null) throw new InvalidOperationException("Player or initial spawn is missing.");
            player.transform.position = new Vector3(-5.5f, groundY + 0.72f, 0);
            spawn.position = player.transform.position;
            flowData.FindProperty("cameraBounds").rectValue = area;
            flowData.ApplyModifiedPropertiesWithoutUndo();
            camera.orthographicSize = CameraSize;
            var followData = new SerializedObject(follow);
            followData.FindProperty("offset").vector3Value = new Vector3(2f, 4.8f, -10f);
            followData.ApplyModifiedPropertiesWithoutUndo();
            follow.ConfigureBounds(area);
            EditorSceneManager.SaveScene(SceneManager.GetActiveScene());
            AssetDatabase.SaveAssets();
            Debug.Log($"Village background saved: position={village.position}, scale={village.localScale}, " +
                $"size={renderer.bounds.size}, grassY={groundY}, sorting=Default/-1000. " +
                $"Camera size={CameraSize}, bounds={area}; three floor renderers hidden, colliders retained. " +
                "Source grass remains continuous across the physical gap X=9..12.");
        }
    }
}
