using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using JacqGame.Collectibles;
using JacqGame.Core;
using JacqGame.Levels;
using JacqGame.Player;
using UnityEditor;
using UnityEditor.Animations;
using UnityEditor.Build.Reporting;
using UnityEditor.SceneManagement;
using UnityEngine;
using Object = UnityEngine.Object;

namespace JacqGame.EditorTools
{
    public static class CampaignBuilder
    {
        public const string JinshiArt = "Assets/Sprites/Art/JinshiPlayerPoses";
        public const string Data = "Assets/Settings/Campaign";
        public static readonly string[] Scenes = {
            "Assets/Scenes/Campaign/PalaceInvestigation.unity",
            "Assets/Scenes/Campaign/OutsideExploration.unity",
            "Assets/Scenes/Campaign/PalaceReturn.unity"
        };
        private static readonly string[] Poses = { "Idle", "Walk", "Run", "Jump", "Hurt" };

        [MenuItem("JacqGame/Campaign/Create or Update Three Levels")]
        public static void Generate()
        {
            if (EditorApplication.isPlayingOrWillChangePlaymode || !EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;
            string originalScene = EditorSceneManager.GetActiveScene().path;
            Directory.CreateDirectory(JinshiArt); Directory.CreateDirectory(Data);
            Directory.CreateDirectory("Assets/Animations/JinshiPlayerPoses"); Directory.CreateDirectory("Assets/Scenes/Campaign");
            // Same extraction routine used for Maomao; only the crop coordinates differ.
            var source = new Texture2D(2, 2, TextureFormat.RGBA32, false);
            try
            {
                source.LoadImage(File.ReadAllBytes("Assets/Sprites/Art/WhatsApp Image 2026-12-08 at 22.30.46.jpeg"));
                var regions = new[] { new RectInt(448,198,155,226), new RectInt(660,201,155,223),
                    new RectInt(858,200,186,224), new RectInt(1082,181,178,211), new RectInt(1296,207,185,221) };
                for (int i = 0; i < Poses.Length; i++)
                    PlayerPoseBuilder.Extract(source, regions[i], Poses[i], JinshiArt, "Jinshi", false);
            }
            finally { Object.DestroyImmediate(source); }
            AssetDatabase.Refresh();
            foreach (string pose in Poses) PlayerPoseBuilder.Import(pose, JinshiArt, "Jinshi");
            var baseController = AssetDatabase.LoadAssetAtPath<RuntimeAnimatorController>("Assets/Animations/SandboxPlayer.controller");
            var overrides = Asset<AnimatorOverrideController>(Data + "/Jinshi.overrideController");
            overrides.runtimeAnimatorController = baseController;
            var replacements = new List<KeyValuePair<AnimationClip, AnimationClip>>();
            foreach (string pose in Poses)
            {
                string path = "Assets/Animations/JinshiPlayerPoses/" + pose + ".anim";
                var clip = Asset<AnimationClip>(path); clip.frameRate = 12;
                AnimationUtility.SetObjectReferenceCurve(clip, EditorCurveBinding.PPtrCurve("Character Visual", typeof(SpriteRenderer), "m_Sprite"),
                    new[] { new ObjectReferenceKeyframe { time = 0, value = AssetDatabase.LoadAssetAtPath<Sprite>(JinshiArt + "/Jinshi_" + pose + ".png") } });
                replacements.Add(new KeyValuePair<AnimationClip, AnimationClip>(
                    AssetDatabase.LoadAssetAtPath<AnimationClip>("Assets/Animations/JacqPlayerPoses/" + pose + ".anim"), clip));
                EditorUtility.SetDirty(clip);
            }
            overrides.ApplyOverrides(replacements); EditorUtility.SetDirty(overrides);
            var maomao = Character("Maomao", baseController, "Assets/Sprites/Art/JacqPlayerPoses/Jacq_Idle.png");
            var jinshi = Character("Jinshi", overrides, JinshiArt + "/Jinshi_Idle.png");
            // Opening a scene may unload assets; persist definitions before changing scenes.
            AssetDatabase.SaveAssets();
            CreateEnemy("SlowGroundEnemy", 1.2f, 4, false, "BoarIdle", "BoarWalk", "BoarDefeated");
            CreateEnemy("FastGroundEnemy", 3.2f, 5, false, "ImperialDogIdle", "ImperialDogRun", "ImperialDogDefeated");
            CreateEnemy("AirPatrolEnemy", 2.0f, 4, true, "RavenFly", "RavenFly", "RavenDefeated");
            string[] titles = { "Fase 1/3 - Ervas do palácio", "Fase 2/3 - Flores do jardim", "Fase 3/3 - Retorno ao palácio" };
            for (int i = 0; i < Scenes.Length; i++)
            {
                var settings = Asset<LevelDefinition>(Data + "/Level0" + (i+1) + ".asset");
                Set(settings, "title", titles[i]);
                Set(settings, "ingredient", new[] { "ERVAS", "FLORES", "RAÍZES" }[i]);
                Set(settings, "character", AssetDatabase.LoadAssetAtPath<CharacterDefinition>(Data + (i == 1 ? "/Jinshi.asset" : "/Maomao.asset")));
                Set(settings, "requiredItems", i + 3);
                AssetDatabase.SaveAssets();
                if (!File.Exists(Scenes[i]))
                {
                    var sandbox = EditorSceneManager.OpenScene(SandboxSceneBuilder.ScenePath);
                    EditorSceneManager.SaveScene(sandbox, Scenes[i], true);
                }
                var scene = EditorSceneManager.OpenScene(Scenes[i]);
                settings = AssetDatabase.LoadAssetAtPath<LevelDefinition>(Data + "/Level0" + (i+1) + ".asset");
                var flow = Object.FindAnyObjectByType<LevelFlowController>();
                var player = Object.FindAnyObjectByType<PlayerController2D>();
                var appearance = player.GetComponent<CharacterAppearance>() ?? player.gameObject.AddComponent<CharacterAppearance>();
                Set(appearance, "definition", settings.Character); appearance.Apply(settings.Character);
                var objective = flow.GetComponent<LevelObjective>() ?? flow.gameObject.AddComponent<LevelObjective>();
                Set(objective, "definition", settings); Set(flow, "definition", settings); Set(flow, "objective", objective);
                var data = new SerializedObject(flow); var paths = data.FindProperty("levelScenes"); paths.arraySize = 3;
                for (int j = 0; j < 3; j++) paths.GetArrayElementAtIndex(j).stringValue = Scenes[j];
                data.ApplyModifiedPropertiesWithoutUndo();
                ConfigureLayout(i);
                CampaignLengthBuilder.Compose(i);
                var audio = new SerializedObject(Object.FindAnyObjectByType<GameAudio>());
                var enemies = Object.FindObjectsByType<EnemyContact2D>(); var array = audio.FindProperty("enemies"); array.arraySize = enemies.Length;
                for (int j = 0; j < enemies.Length; j++) array.GetArrayElementAtIndex(j).objectReferenceValue = enemies[j];
                audio.ApplyModifiedPropertiesWithoutUndo();
                EditorSceneManager.SaveScene(scene);
            }
            var buildScenes = Scenes.Concat(new[] { SandboxSceneBuilder.ScenePath }).ToList();
            foreach (var item in EditorBuildSettings.scenes) if (!buildScenes.Contains(item.path)) buildScenes.Add(item.path);
            EditorBuildSettings.scenes = buildScenes.Select(p => new EditorBuildSettingsScene(p, true)).ToArray();
            AssetDatabase.SaveAssets();
            EditorSceneManager.OpenScene(string.IsNullOrEmpty(originalScene) ? Scenes[0] : originalScene);
            Debug.Log("Campaign saved: extended four-section layouts, Maomao/Jinshi/Maomao. Sandbox source untouched.");
        }

        [MenuItem("JacqGame/Campaign/Open First Level")]
        public static void Open()
        {
            if (!EditorApplication.isPlayingOrWillChangePlaymode && EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo())
                EditorSceneManager.OpenScene(Scenes[0]);
        }
        [MenuItem("JacqGame/Campaign/Build Windows x64")]
        public static void Build()
        {
            if (EditorApplication.isPlayingOrWillChangePlaymode || !EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;
            Directory.CreateDirectory("Builds/Campaign"); Directory.CreateDirectory("Logs");
            var report = BuildPipeline.BuildPlayer(new BuildPlayerOptions {
                scenes = Scenes.Concat(new[] { SandboxSceneBuilder.ScenePath }).ToArray(),
                locationPathName = "Builds/Campaign/JacqGame.exe", target = BuildTarget.StandaloneWindows64, options = BuildOptions.Development });
            File.WriteAllText("Logs/CampaignBuildResult.txt", $"{report.summary.result}; errors={report.summary.totalErrors}; warnings={report.summary.totalWarnings}");
            if (report.summary.result != BuildResult.Succeeded) throw new InvalidOperationException("Campaign build failed.");
            Debug.Log("Campaign Windows x64 build succeeded.");
        }
        private static void ConfigureLayout(int phase)
        {
            foreach (var old in Object.FindObjectsByType<EnemyContact2D>()) Object.DestroyImmediate(old.gameObject);
            var enemyRoot = GameObject.Find("Campaign Enemies") ?? new GameObject("Campaign Enemies");
            if (phase == 0) SpawnEnemy("SlowGroundEnemy", new Vector2(17,0.6f), enemyRoot.transform);
            if (phase == 1)
            {
                SpawnEnemy("SlowGroundEnemy", new Vector2(11,0.6f), enemyRoot.transform);
                SpawnEnemy("FastGroundEnemy", new Vector2(26,0.6f), enemyRoot.transform);
                SpawnEnemy("AirPatrolEnemy", new Vector2(18,2.8f), enemyRoot.transform);
            }
            if (phase == 2)
            {
                SpawnEnemy("FastGroundEnemy", new Vector2(16,0.6f), enemyRoot.transform);
                SpawnEnemy("FastGroundEnemy", new Vector2(27,0.6f), enemyRoot.transform);
                SpawnEnemy("AirPatrolEnemy", new Vector2(22,2.8f), enemyRoot.transform);
            }
            Vector2[][] layouts = {
                new[] { new Vector2(-1,1.2f), new Vector2(2.5f,2.8f), new Vector2(8,4) },
                new[] { new Vector2(1,1.1f), new Vector2(5,2.3f), new Vector2(10,3.8f) },
                new[] { new Vector2(2,1.0f), new Vector2(7,2.3f), new Vector2(12,3.6f) }
            };
            var platforms = new[] { "Platform Low", "Platform High", "Climb Exit Platform" };
            for (int i = 0; i < platforms.Length; i++) GameObject.Find(platforms[i]).transform.position = layouts[phase][i];
            // Leave ground herbs clear of platform projections, so players can land beside them.
            float[][] itemX = { new[] { -3f,5f,10.5f,23f,29f }, new[] { -3f,7f,13f,20f,29f }, new[] { -3f,5f,14.5f,21.5f,30f } };
            var herbs = Object.FindObjectsByType<Collectible2D>().Where(c => new SerializedObject(c).FindProperty("itemCount").intValue > 0).OrderBy(c => c.name).ToArray();
            if (herbs.Length < 5) throw new InvalidOperationException("Campaign needs five existing score pickups.");
            for (int i = 0; i < herbs.Length; i++) herbs[i].transform.position = new Vector3(itemX[phase][i % 5], 0.55f, 0);
        }
        private static void SpawnEnemy(string prefab, Vector2 position, Transform parent)
        {
            var instance = (GameObject)PrefabUtility.InstantiatePrefab(AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Prefabs/" + prefab + ".prefab"));
            instance.transform.SetParent(parent, true); instance.transform.position = position;
        }
        private static void CreateEnemy(string name, float speed, float distance, bool air, string idle, string moving, string defeated)
        {
            var root = PrefabUtility.LoadPrefabContents("Assets/Prefabs/SandboxEnemy.prefab");
            try
            {
                root.name = name;
                if (air)
                {
                    Object.DestroyImmediate(root.GetComponent<PatrolEnemy2D>());
                    Object.DestroyImmediate(root.GetComponent<EnemyGroundMovement2D>());
                    var flight = root.AddComponent<AirPatrolEnemy2D>(); Set(flight,"speed",speed); Set(flight,"patrolDistance",distance);
                    root.transform.localScale = new Vector3(1.1f,0.65f,1);
                }
                else
                {
                    var patrol = root.GetComponent<PatrolEnemy2D>(); Set(patrol,"speed",speed); Set(patrol,"useSpawnRelativeRange",true); Set(patrol,"patrolDistance",distance);
                }
                Set(root.GetComponent<EnemyContact2D>(), "contactDamage", 1);
                var visual = root.GetComponentInChildren<EnemyVisual2D>();
                Sprite Pose(string pose) => AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Sprites/Art/Enemies/" + pose + ".png");
                visual.GetComponent<SpriteRenderer>().sprite = Pose(idle);
                visual.transform.localPosition = air ? Vector3.zero : Vector3.down * 0.5f;
                var scale = root.transform.localScale;
                visual.transform.localScale = new Vector3(1f / scale.x, 1f / scale.y, 1f);
                Set(visual, "moving", Pose(moving));
                Set(visual, "defeated", Pose(defeated));
                PrefabUtility.SaveAsPrefabAsset(root, "Assets/Prefabs/" + name + ".prefab");
            }
            finally { PrefabUtility.UnloadPrefabContents(root); }
        }
        private static CharacterDefinition Character(string name, RuntimeAnimatorController controller, string idle)
        {
            var asset = Asset<CharacterDefinition>(Data + "/" + name + ".asset");
            Set(asset,"displayName",name); Set(asset,"controller",controller); Set(asset,"idle",AssetDatabase.LoadAssetAtPath<Sprite>(idle));
            return asset;
        }
        private static T Asset<T>(string path) where T : Object
        {
            var asset = AssetDatabase.LoadAssetAtPath<T>(path);
            if (asset != null) return asset;
            asset = typeof(ScriptableObject).IsAssignableFrom(typeof(T)) ? (T)(Object)ScriptableObject.CreateInstance(typeof(T)) : (T)Activator.CreateInstance(typeof(T));
            AssetDatabase.CreateAsset(asset,path); return asset;
        }
        private static void Set(Object target, string field, object value)
        {
            var data = new SerializedObject(target); var p = data.FindProperty(field);
            if (value is Object obj) p.objectReferenceValue = obj;
            else if (value is int integer) p.intValue = integer;
            else if (value is float number) p.floatValue = number;
            else if (value is bool flag) p.boolValue = flag;
            else if (value is string text) p.stringValue = text;
            data.ApplyModifiedPropertiesWithoutUndo(); EditorUtility.SetDirty(target);
        }
    }
}
