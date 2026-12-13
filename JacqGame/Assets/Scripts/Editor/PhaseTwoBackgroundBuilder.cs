using System;
using JacqGame.CameraSystem;
using JacqGame.Levels;
using JacqGame.Player;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace JacqGame.EditorTools
{
    // Scene composition only: never changes the other campaign scenes or player prefab.
    public static class PhaseTwoBackgroundBuilder
    {
        public const string ImagePath = "Assets/Sprites/Art/Jardim Imperial entre Cerejeiras e Montanhas.png";
        public const string BackgroundName = "Background_ImperialGarden";
        private const float WorldWidth = 46.8f;
        private const float GroundRow = 539f; // Pixel row measured from the top of the 2172x724 source.

        [MenuItem("JacqGame/Campaign/Apply Phase 2 Panorama")]
        public static void Apply()
        {
            if (EditorApplication.isPlayingOrWillChangePlaymode ||
                !EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;
            EditorSceneManager.OpenScene(CampaignBuilder.Scenes[1]);
            AssetDatabase.ImportAsset(ImagePath);
            var importer = AssetImporter.GetAtPath(ImagePath) as TextureImporter;
            if (importer == null) throw new InvalidOperationException("Phase 2 panorama not found: " + ImagePath);
            importer.textureType = TextureImporterType.Sprite;
            importer.spriteImportMode = SpriteImportMode.Single;
            importer.spritePixelsPerUnit = 100;
            importer.filterMode = FilterMode.Point;
            importer.textureCompression = TextureImporterCompression.Uncompressed;
            importer.mipmapEnabled = false;
            importer.npotScale = TextureImporterNPOTScale.None;
            importer.maxTextureSize = 4096;
            importer.wrapMode = TextureWrapMode.Clamp;
            var settings = new TextureImporterSettings();
            importer.ReadTextureSettings(settings);
            settings.spriteMeshType = SpriteMeshType.FullRect;
            settings.spriteAlignment = (int)SpriteAlignment.Center;
            settings.spritePivot = Vector2.one * 0.5f;
            importer.SetTextureSettings(settings);
            importer.SaveAndReimport();
            var sprite = AssetDatabase.LoadAssetAtPath<Sprite>(ImagePath);
            var visual = GameObject.Find(BackgroundName) ?? GameObject.Find("Background_Village");
            if (sprite == null || visual == null) throw new InvalidOperationException("Missing phase 2 background composition.");
            visual.name = BackgroundName;
            float groundY = GameObject.Find("Ground Left").GetComponent<Collider2D>().bounds.max.y;
            float scale = WorldWidth / sprite.bounds.size.x;
            float groundLocalY = sprite.bounds.max.y - GroundRow / sprite.pixelsPerUnit;
            visual.transform.position = new Vector3(13, groundY - groundLocalY * scale, 5);
            visual.transform.localScale = new Vector3(scale / visual.transform.parent.lossyScale.x,
                scale / visual.transform.parent.lossyScale.y, 1);
            var renderer = visual.GetComponent<SpriteRenderer>();
            renderer.sprite = sprite;
            renderer.color = Color.white;
            renderer.sortingLayerName = "Default";
            renderer.sortingOrder = -1000;

            // A small inset prevents sampling beyond the illustration during smooth follow.
            Bounds art = renderer.bounds;
            Rect bounds = Rect.MinMaxRect(art.min.x + 0.05f, art.min.y + 0.05f, art.max.x - 0.05f, art.max.y - 0.05f);
            var flow = UnityEngine.Object.FindAnyObjectByType<LevelFlowController>();
            var flowData = new SerializedObject(flow);
            flowData.FindProperty("cameraBounds").rectValue = bounds;
            var spawn = (Transform)flowData.FindProperty("initialSpawn").objectReferenceValue;
            spawn.position = new Vector3(-7.7f, groundY + 0.72f, 0);
            UnityEngine.Object.FindAnyObjectByType<PlayerController2D>().transform.position = spawn.position;
            flowData.ApplyModifiedPropertiesWithoutUndo();
            // The existing floor ends at X=35. Keep the exit's approach on that floor.
            GameObject.Find("Level Exit").transform.position = new Vector3(34.4f, groundY + 1.1f, 0);
            // The painted gate replaces only the provisional white marker, not its trigger.
            GameObject.Find("Level Exit").GetComponent<SpriteRenderer>().enabled = false;
            var camera = Camera.main;
            camera.orthographicSize = 6.5f;
            var follow = camera.GetComponent<CameraFollow2D>();
            var cameraData = new SerializedObject(follow);
            cameraData.FindProperty("offset").vector3Value = new Vector3(2, 4.2f, -10);
            cameraData.ApplyModifiedPropertiesWithoutUndo();
            follow.ConfigureBounds(bounds);
            if (GameObject.Find(CampaignLengthBuilder.RootName) != null) CampaignLengthBuilder.Compose(1);
            EditorSceneManager.SaveScene(SceneManager.GetActiveScene());
            AssetDatabase.SaveAssets();
            Debug.Log($"Phase 2 panorama: scale={scale}, position={visual.transform.position}, size={art.size}, " +
                $"groundY={groundY}, camera size=6.5, bounds={bounds}, spawn={spawn.position}, exit X=34.4. " +
                "Original image and gameplay components preserved; drawn stairs/bridge are decorative.");
        }
    }
}
