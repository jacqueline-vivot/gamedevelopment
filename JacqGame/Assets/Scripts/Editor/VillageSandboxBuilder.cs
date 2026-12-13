using System;
using System.IO;
using JacqGame.Collectibles;
using JacqGame.Core;
using JacqGame.Levels;
using JacqGame.Player;
using JacqGame.UI;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using Object = UnityEngine.Object;

namespace JacqGame.EditorTools
{
    // Additive and repeatable scene composition; never rebuilds geometry or the camera.
    public static class VillageSandboxBuilder
    {
        public const string Art = "Assets/Sprites/Art/VillageProps";
        private static readonly string[] Names = { "Chocolate", "Herb", "EnergyVial", "Lantern", "Platform" };

        [MenuItem("JacqGame/Sandbox/Apply Village Gameplay Upgrade")]
        public static void Apply()
        {
            if (EditorApplication.isPlayingOrWillChangePlaymode || !EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;
            EditorSceneManager.OpenScene(SandboxSceneBuilder.ScenePath);
            Directory.CreateDirectory(Art);
            foreach (string name in Names)
            {
                // Raw generated sources stay in Logs. The ready-to-use PNGs are assets.
                string source = "Logs/VillageArtSources/" + name + ".png";
                string destination = Art + "/" + name + ".png";
                if (!File.Exists(destination)) PrepareSprite(source, destination, name == "Platform" ? 256 : name == "Lantern" ? 96 : 64);
            }
            AssetDatabase.Refresh();
            foreach (string name in Names) Import(name);
            var root = PrefabUtility.LoadPrefabContents("Assets/Prefabs/SandboxPlayer.prefab");
            try
            {
                if (root.GetComponent<PlayerEnergy>() == null) root.AddComponent<PlayerEnergy>();
                // Exactly 25% above the original 0.95 scale, never compounded on reapply.
                root.transform.Find("Character Visual").localScale = new Vector3(1.1875f, 1.1875f, 1);
                PrefabUtility.SaveAsPrefabAsset(root, "Assets/Prefabs/SandboxPlayer.prefab");
            }
            finally { PrefabUtility.UnloadPrefabContents(root); }
            UpgradePickup("SandboxCollectible", "Herb", new Vector2(0.70f, 0.70f), "HerbCollectible");
            UpgradePickup("SandboxHealingCollectible", "Chocolate", new Vector2(0.55f, 0.70f), "ChocolateCollectible");
            var vial = Object.Instantiate(AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Prefabs/SandboxCollectible.prefab"));
            try
            {
                vial.name = "EnergyVialCollectible";
                vial.transform.rotation = Quaternion.identity;
                var data = new SerializedObject(vial.GetComponent<Collectible2D>());
                data.FindProperty("points").intValue = 0; data.FindProperty("itemCount").intValue = 0;
                data.FindProperty("healingLives").intValue = 0; data.FindProperty("energyAmount").floatValue = 40;
                data.ApplyModifiedPropertiesWithoutUndo();
                SetArt(vial, "EnergyVial", new Vector2(0.55f, 0.80f));
                PrefabUtility.SaveAsPrefabAsset(vial, "Assets/Prefabs/EnergyVialCollectible.prefab");
            }
            finally { Object.DestroyImmediate(vial); }
            root = PrefabUtility.LoadPrefabContents("Assets/Prefabs/SandboxCheckpoint.prefab");
            try
            {
                var visual = SetArt(root, "Lantern", new Vector2(0.85f, 1.75f));
                visual.transform.localPosition = new Vector3(0, (0.875f - 0.6f) / root.transform.lossyScale.y, 0);
                visual.color = new Color(0.70f, 0.70f, 0.70f);
                Reference(root.GetComponent<Checkpoint2D>(), "marker", visual);
                PrefabUtility.SaveAsPrefabAsset(root, "Assets/Prefabs/SandboxCheckpoint.prefab");
            }
            finally { PrefabUtility.UnloadPrefabContents(root); }

            var geometry = GameObject.Find("Test Geometry").transform;
            if (GameObject.Find("Village Solid Ground") == null)
            {
                var ground = new GameObject("Village Solid Ground");
                ground.transform.SetParent(geometry, false);
                ground.transform.position = new Vector3(10.5f, -0.5f, 0);
                var collider = ground.AddComponent<BoxCollider2D>();
                collider.size = new Vector2(3.02f, 1);
                collider.sharedMaterial = GameObject.Find("Ground Left").GetComponent<BoxCollider2D>().sharedMaterial;
            }
            foreach (string platform in new[] { "Platform Low", "Platform High", "Climb Exit Platform" })
            {
                var item = GameObject.Find(platform);
                var visual = SetArt(item, "Platform", item.GetComponent<BoxCollider2D>().bounds.size);
                visual.transform.localPosition = Vector3.zero;
            }
            foreach (var item in Object.FindObjectsByType<Collectible2D>())
            {
                var data = new SerializedObject(item);
                if (data.FindProperty("energyAmount").floatValue > 0) continue;
                bool healing = data.FindProperty("healingLives").intValue > 0;
                SetArt(item.gameObject, healing ? "Chocolate" : "Herb", healing ? new Vector2(0.55f, 0.70f) : new Vector2(0.70f, 0.70f));
            }
            var props = GameObject.Find("Village Pickups") ?? new GameObject("Village Pickups");
            for (int i = 0; i < 2; i++)
            {
                string name = "Energy Vial " + (i + 1);
                if (GameObject.Find(name) != null) continue;
                var instance = (GameObject)PrefabUtility.InstantiatePrefab(AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Prefabs/EnergyVialCollectible.prefab"));
                instance.name = name; instance.transform.SetParent(props.transform, true);
                instance.transform.position = new Vector3(i == 0 ? 5.5f : 20.5f, 0.65f, 0);
            }
            var player = Object.FindAnyObjectByType<PlayerController2D>();
            Reference(Object.FindAnyObjectByType<SessionUI>(), "playerEnergy", player.GetComponent<PlayerEnergy>());
            var audioData = new SerializedObject(Object.FindAnyObjectByType<GameAudio>());
            var array = audioData.FindProperty("collectibles");
            var all = Object.FindObjectsByType<Collectible2D>(); array.arraySize = all.Length;
            for (int i = 0; i < all.Length; i++) array.GetArrayElementAtIndex(i).objectReferenceValue = all[i];
            audioData.ApplyModifiedPropertiesWithoutUndo();
            EditorSceneManager.SaveScene(EditorSceneManager.GetActiveScene());
            AssetDatabase.SaveAssets();
            Debug.Log("Village upgrade saved: energy, props, solid ground X=9..12; camera, background and enemy behaviours preserved.");
        }

        private static void UpgradePickup(string oldName, string art, Vector2 size, string reusableName)
        {
            var root = PrefabUtility.LoadPrefabContents("Assets/Prefabs/" + oldName + ".prefab");
            try
            {
                SetArt(root, art, size);
                PrefabUtility.SaveAsPrefabAsset(root, "Assets/Prefabs/" + oldName + ".prefab");
                PrefabUtility.SaveAsPrefabAsset(root, "Assets/Prefabs/" + reusableName + ".prefab");
            }
            finally { PrefabUtility.UnloadPrefabContents(root); }
        }
        private static SpriteRenderer SetArt(GameObject item, string name, Vector2 worldSize)
        {
            foreach (var old in item.GetComponentsInChildren<SpriteRenderer>(true)) old.enabled = false;
            var child = item.transform.Find("Village Visual");
            if (child == null) { child = new GameObject("Village Visual").transform; child.SetParent(item.transform, false); }
            var visual = child.GetComponent<SpriteRenderer>();
            if (visual == null) visual = child.gameObject.AddComponent<SpriteRenderer>();
            visual.enabled = true; visual.sprite = AssetDatabase.LoadAssetAtPath<Sprite>(Art + "/" + name + ".png");
            visual.color = Color.white; visual.sortingOrder = 5;
            var rootRenderer = item.GetComponent<SpriteRenderer>();
            if (rootRenderer != null) visual.sharedMaterial = rootRenderer.sharedMaterial;
            child.localPosition = Vector3.zero;
            child.rotation = Quaternion.identity;
            var s = visual.sprite.bounds.size;
            child.localScale = new Vector3(worldSize.x / s.x / item.transform.lossyScale.x, worldSize.y / s.y / item.transform.lossyScale.y, 1);
            return visual;
        }
        private static void Reference(Object component, string field, Object value)
        {
            var data = new SerializedObject(component); data.FindProperty(field).objectReferenceValue = value;
            data.ApplyModifiedPropertiesWithoutUndo();
        }
        private static void Import(string name)
        {
            var importer = (TextureImporter)AssetImporter.GetAtPath(Art + "/" + name + ".png");
            importer.textureType = TextureImporterType.Sprite; importer.spriteImportMode = SpriteImportMode.Single;
            importer.filterMode = FilterMode.Point; importer.textureCompression = TextureImporterCompression.Uncompressed;
            importer.mipmapEnabled = false; importer.alphaIsTransparency = true; importer.spritePixelsPerUnit = 64;
            importer.npotScale = TextureImporterNPOTScale.None;
            var settings = new TextureImporterSettings(); importer.ReadTextureSettings(settings);
            settings.spriteMeshType = SpriteMeshType.FullRect; importer.SetTextureSettings(settings);
            importer.SaveAndReimport();
        }
        private static void PrepareSprite(string source, string destination, int longest)
        {
            var texture = new Texture2D(2, 2, TextureFormat.RGBA32, false);
            if (!File.Exists(source) || !texture.LoadImage(File.ReadAllBytes(source))) throw new InvalidOperationException("Missing generated source: " + source);
            var colors = texture.GetPixels32();
            int x0 = texture.width, y0 = texture.height, x1 = 0, y1 = 0;
            for (int y = 0; y < texture.height; y++) for (int x = 0; x < texture.width; x++)
                if (colors[y * texture.width + x].a >= 220)
                { x0 = Mathf.Min(x0, x); y0 = Mathf.Min(y0, y); x1 = Mathf.Max(x1, x); y1 = Mathf.Max(y1, y); }
            if (x1 < x0) throw new InvalidOperationException("Generated source has no opaque subject: " + source);
            float ratio = (float)longest / Mathf.Max(x1 - x0 + 1, y1 - y0 + 1);
            int w = Mathf.Max(1, Mathf.RoundToInt((x1-x0+1)*ratio)), h = Mathf.Max(1, Mathf.RoundToInt((y1-y0+1)*ratio));
            var output = new Texture2D(w + 4, h + 4, TextureFormat.RGBA32, false);
            var result = new Color32[(w+4)*(h+4)];
            for (int y = 0; y < h; y++) for (int x = 0; x < w; x++)
            {
                var c = colors[(y0 + Mathf.Min(y1-y0, Mathf.FloorToInt(y/ratio))) * texture.width + x0 + Mathf.Min(x1-x0, Mathf.FloorToInt(x/ratio))];
                if (c.a < 220) c = new Color32(0,0,0,0); else c.a = 255;
                result[(y+2)*(w+4)+x+2] = c;
            }
            output.SetPixels32(result); output.Apply(); File.WriteAllBytes(destination, output.EncodeToPNG());
            Object.DestroyImmediate(texture); Object.DestroyImmediate(output);
        }
    }
}
