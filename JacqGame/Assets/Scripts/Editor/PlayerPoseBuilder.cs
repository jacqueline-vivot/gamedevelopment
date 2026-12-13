using System;
using System.Collections.Generic;
using System.IO;
using JacqGame.Player;
using UnityEditor;
using UnityEditor.Animations;
using UnityEditor.SceneManagement;
using UnityEngine;
using Object = UnityEngine.Object;

namespace JacqGame.EditorTools
{
    // Coordinates refer to the original concept sheet, with Y measured from its top.
    // Original RGB pixels are copied, never redrawn or resampled.
    public static class PlayerPoseBuilder
    {
        public const string Output = "Assets/Sprites/Art/JacqPlayerPoses";
        private const string Source = "Assets/Sprites/Art/Ficha de Personagem_ Jacq, Heroína Boticária.png";
        private const string Prefab = "Assets/Prefabs/SandboxPlayer.prefab";
        private const string Clips = "Assets/Animations/JacqPlayerPoses";
        private static readonly string[] Names = { "Idle", "Walk", "Run", "Jump", "Hurt" };
        private static readonly RectInt[] Regions = {
            new RectInt(493, 235, 163, 215), new RectInt(732, 240, 163, 210),
            new RectInt(1002, 246, 158, 204), new RectInt(1213, 234, 179, 180),
            new RectInt(1215, 637, 164, 211)
        };

        [MenuItem("JacqGame/Sandbox/Extract and Apply Player Poses")]
        public static void Apply()
        {
            if (EditorApplication.isPlayingOrWillChangePlaymode ||
                !EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;
            Directory.CreateDirectory(Output);
            Directory.CreateDirectory(Clips);
            var sheet = new Texture2D(2, 2, TextureFormat.RGBA32, false);
            try
            {
                if (!sheet.LoadImage(File.ReadAllBytes(Source))) throw new InvalidOperationException("Cannot read concept sheet.");
                for (int i = 0; i < Names.Length; i++) Extract(sheet, Regions[i], Names[i]);
            }
            finally { Object.DestroyImmediate(sheet); }
            AssetDatabase.Refresh();
            foreach (string name in Names) Import(name);
            ConfigureAnimator();
            var root = PrefabUtility.LoadPrefabContents(Prefab);
            try
            {
                var visual = root.transform.Find("Temporary Rectangle") ?? root.transform.Find("Character Visual");
                if (visual == null) throw new InvalidOperationException("Existing player visual not found.");
                visual.name = "Character Visual";
                visual.localPosition = new Vector3(0, -0.7f, 0);
                visual.localScale = new Vector3(1.1875f, 1.1875f, 1);
                var renderer = visual.GetComponent<SpriteRenderer>();
                renderer.sprite = Sprite("Idle");
                renderer.flipX = false;
                var data = new SerializedObject(root.GetComponent<PlayerAnimationPresenter>());
                data.FindProperty("visual").objectReferenceValue = renderer;
                data.ApplyModifiedPropertiesWithoutUndo();
                PrefabUtility.SaveAsPrefabAsset(root, Prefab);
            }
            finally { PrefabUtility.UnloadPrefabContents(root); }
            AssetDatabase.SaveAssets();
            Debug.Log("Player poses applied: original pixels, transparent 256x256, feet at y=16, PPU 128. Physics and camera unchanged.");
        }

        private static bool Background(Color32 c)
        {
            int min = Mathf.Min(c.r, Mathf.Min(c.g, c.b));
            int max = Mathf.Max(c.r, Mathf.Max(c.g, c.b));
            return min > 185 && max - min < 28;
        }

        public static void Extract(Texture2D sheet, RectInt r, string name, string directory = Output, string prefix = "Jacq", bool maomaoCleanup = true)
        {
            int w = r.width, h = r.height;
            var pixels = sheet.GetPixels32();
            var crop = new Color32[w * h];
            for (int y = 0; y < h; y++)
                for (int x = 0; x < w; x++)
                    crop[y * w + x] = pixels[(sheet.height - r.yMax + y) * sheet.width + r.x + x];
            var removed = new bool[crop.Length];
            var queue = new Queue<int>();
            // One speed line touches the Run silhouette; remove its orange pixels
            // only in the margin left of the character, never the flower or ribbons.
            if (maomaoCleanup && name == "Run")
                for (int y = 0; y < h; y++)
                    for (int x = 0; x < w && r.x + x < 1025; x++)
                    {
                        Color32 c = crop[y * w + x];
                        if (c.r > 190 && c.g > 95 && c.g < 210 && c.b < 140 && c.r > c.g * 1.1f)
                            removed[y * w + x] = true;
                    }
            // Flood only the exterior: white eye details enclosed by outlines survive.
            for (int y = 0; y < h; y++)
                for (int x = 0; x < w; x++)
                    if (x == 0 || x == w - 1 || y == 0 || y == h - 1)
                        Seed(y * w + x);
            while (queue.Count > 0)
            {
                int p = queue.Dequeue(), x = p % w, y = p / w;
                if (x > 0) Seed(p - 1);
                if (x < w - 1) Seed(p + 1);
                if (y > 0) Seed(p - w);
                if (y < h - 1) Seed(p + w);
            }
            // The source's flat gray/lavender floor shadow is outside the boots.
            for (int y = 0; y < Mathf.Min(35, h); y++)
                for (int x = 0; x < w; x++)
                {
                    int p = y * w + x;
                    Color32 c = crop[p];
                    int min = Mathf.Min(c.r, Mathf.Min(c.g, c.b));
                    int max = Mathf.Max(c.r, Mathf.Max(c.g, c.b));
                    if (min > 85 && max - min < 32) removed[p] = true;
                }
            // Keep the character's connected silhouette; discard detached effects/debris.
            var seen = new bool[crop.Length];
            var largest = new List<int>();
            for (int p = 0; p < crop.Length; p++)
            {
                if (seen[p] || removed[p]) continue;
                var component = new List<int>();
                queue.Enqueue(p); seen[p] = true;
                while (queue.Count > 0)
                {
                    int q = queue.Dequeue(); component.Add(q);
                    int x = q % w, y = q / w;
                    for (int dy = -1; dy <= 1; dy++)
                        for (int dx = -1; dx <= 1; dx++)
                        {
                            int nx = x + dx, ny = y + dy, n = ny * w + nx;
                            if (nx < 0 || nx >= w || ny < 0 || ny >= h || seen[n] || removed[n]) continue;
                            seen[n] = true; queue.Enqueue(n);
                        }
                }
                if (component.Count > largest.Count) largest = component;
            }
            if (largest.Count < 2000) throw new InvalidOperationException("Empty pose " + name);
            int minX = w, minY = h, maxX = 0, maxY = 0;
            foreach (int p in largest)
            {
                minX = Mathf.Min(minX, p % w); maxX = Mathf.Max(maxX, p % w);
                minY = Mathf.Min(minY, p / w); maxY = Mathf.Max(maxY, p / w);
            }
            var output = new Texture2D(256, 256, TextureFormat.RGBA32, false);
            var result = new Color32[256 * 256];
            int offsetX = (256 - (maxX - minX + 1)) / 2;
            foreach (int p in largest)
                result[(p / w - minY + 16) * 256 + p % w - minX + offsetX] = crop[p];
            output.SetPixels32(result); output.Apply();
            File.WriteAllBytes(directory + "/" + prefix + "_" + name + ".png", output.EncodeToPNG());
            Object.DestroyImmediate(output);
            Debug.Log($"Extracted {name}: silhouette {maxX-minX+1}x{maxY-minY+1}; {largest.Count} source pixels.");
            void Seed(int p)
            {
                if (removed[p] || !Background(crop[p])) return;
                removed[p] = true; queue.Enqueue(p);
            }
        }

        private static Sprite Sprite(string name) => AssetDatabase.LoadAssetAtPath<Sprite>(Output + "/Jacq_" + name + ".png");
        public static void Import(string name, string directory = Output, string prefix = "Jacq")
        {
            string path = directory + "/" + prefix + "_" + name + ".png";
            var importer = (TextureImporter)AssetImporter.GetAtPath(path);
            importer.textureType = TextureImporterType.Sprite;
            importer.spriteImportMode = SpriteImportMode.Single;
            importer.spritePixelsPerUnit = 128;
            importer.filterMode = FilterMode.Point;
            importer.textureCompression = TextureImporterCompression.Uncompressed;
            importer.mipmapEnabled = false;
            importer.alphaIsTransparency = true;
            importer.npotScale = TextureImporterNPOTScale.None;
            var settings = new TextureImporterSettings(); importer.ReadTextureSettings(settings);
            settings.spriteAlignment = (int)SpriteAlignment.Custom;
            settings.spritePivot = new Vector2(0.5f, 16f / 256f);
            settings.spriteMeshType = SpriteMeshType.FullRect;
            importer.SetTextureSettings(settings);
            importer.SaveAndReimport();
        }

        private static void ConfigureAnimator()
        {
            var controller = AssetDatabase.LoadAssetAtPath<AnimatorController>("Assets/Animations/SandboxPlayer.controller");
            var machine = controller.layers[0].stateMachine;
            foreach (var state in machine.states) machine.RemoveState(state.state);
            foreach (var transition in machine.anyStateTransitions) machine.RemoveAnyStateTransition(transition);
            if (Array.FindIndex(controller.parameters, p => p.name == "Hurt") < 0)
                controller.AddParameter("Hurt", AnimatorControllerParameterType.Bool);
            for (int i = 0; i < Names.Length; i++)
            {
                string name = Names[i], path = Clips + "/" + name + ".anim";
                var clip = AssetDatabase.LoadAssetAtPath<AnimationClip>(path);
                if (clip == null) { clip = new AnimationClip(); AssetDatabase.CreateAsset(clip, path); }
                clip.frameRate = 12;
                AnimationUtility.SetObjectReferenceCurve(clip, EditorCurveBinding.PPtrCurve("Character Visual", typeof(SpriteRenderer), "m_Sprite"),
                    new[] { new ObjectReferenceKeyframe { time = 0, value = Sprite(name) } });
                var state = machine.AddState(name, new Vector3(250, i * 65));
                state.motion = clip; state.writeDefaultValues = false;
                if (name == "Idle") machine.defaultState = state;
                var t = machine.AddAnyStateTransition(state);
                t.duration = 0; t.hasExitTime = false; t.canTransitionToSelf = false;
                t.AddCondition(name == "Hurt" ? AnimatorConditionMode.If : AnimatorConditionMode.IfNot, 0, "Hurt");
                if (name == "Hurt") continue;
                if (name == "Jump")
                {
                    t.AddCondition(AnimatorConditionMode.IfNot, 0, "Grounded");
                    t.AddCondition(AnimatorConditionMode.IfNot, 0, "Climbing");
                    continue;
                }
                t.AddCondition(AnimatorConditionMode.If, 0, "Grounded");
                t.AddCondition(name == "Idle" ? AnimatorConditionMode.Less : AnimatorConditionMode.Greater, 0.1f, "Speed");
                if (name != "Idle") t.AddCondition(name == "Run" ? AnimatorConditionMode.If : AnimatorConditionMode.IfNot, 0, "Running");
            }
            EditorUtility.SetDirty(controller);
        }
    }
}
