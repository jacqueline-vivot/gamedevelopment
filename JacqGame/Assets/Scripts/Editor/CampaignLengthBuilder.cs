using System;
using System.IO;
using System.Linq;
using JacqGame.CameraSystem;
using JacqGame.Collectibles;
using JacqGame.Core;
using JacqGame.Health;
using JacqGame.Levels;
using JacqGame.Player;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using Object = UnityEngine.Object;

namespace JacqGame.EditorTools
{
    // Editor composition of existing components. No new gameplay or movement rules.
    public static class CampaignLengthBuilder
    {
        public const string RootName = "Extended Route";
        private const string ArtFolder = "Assets/Settings/Campaign/BackgroundSegments";

        [MenuItem("JacqGame/Campaign/Extend Three Levels")]
        public static void Apply()
        {
            if (EditorApplication.isPlayingOrWillChangePlaymode || !EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;
            for (int phase = 0; phase < 3; phase++)
            {
                var scene = EditorSceneManager.OpenScene(CampaignBuilder.Scenes[phase]);
                Compose(phase);
                EditorSceneManager.SaveScene(scene);
                AssetDatabase.SaveAssets();
            }
            AssetDatabase.SaveAssets();
            EditorSceneManager.OpenScene(CampaignBuilder.Scenes[0]);
            Debug.Log("Extended campaign saved. Speeds/physics/character sizes unchanged; Sandbox untouched.");
        }

        public static void Compose(int phase)
        {
            if (SceneManager.GetActiveScene().path != CampaignBuilder.Scenes[phase])
                throw new InvalidOperationException("Open the matching campaign scene before composing the route.");
            var previous = GameObject.Find(RootName);
            if (previous != null) Object.DestroyImmediate(previous);
            var root = new GameObject(RootName).transform;
            var sections = Enumerable.Range(0, 4).Select(i => new GameObject(new[] {
                "01 - Inicio", "02 - Exploracao", "03 - Desafio", "04 - Aproximacao final" }[i]).transform).ToArray();
            foreach (var section in sections) section.SetParent(root, false);
            var background = GameObject.Find(phase == 1 ? PhaseTwoBackgroundBuilder.BackgroundName : "Background_Village").GetComponent<SpriteRenderer>();
            var oldTiles = background.transform.Find("Extended Background");
            if (oldTiles != null) Object.DestroyImmediate(oldTiles.gameObject);
            var tileRoot = new GameObject("Extended Background").transform;
            tileRoot.SetParent(background.transform, false);
            var source = background.sprite;
            float scale = background.transform.lossyScale.x;
            float left = 13 - source.bounds.size.x * scale * 0.5f;
            float width = source.rect.width;
            // Village cuts exclude the detached cherry tips and the right palace's roof eave.
            float leftCap = phase == 1 ? 400 : 435;
            float middleWidth = phase == 1 ? 1372 : 1280;
            int repeats = phase == 1 ? 25 : phase == 2 ? 29 : 27;
            float cursor = left;
            string prefix = phase == 1 ? "Garden" : "Village";
            if (!Directory.Exists(ArtFolder)) { Directory.CreateDirectory(ArtFolder); AssetDatabase.Refresh(); }
            var startSprite = Segment(source, prefix + "_Start", new Rect(0, 0, leftCap, source.rect.height));
            var middleSprite = Segment(source, prefix + "_Middle", new Rect(leftCap, 0, middleWidth, source.rect.height));
            var endSprite = Segment(source, prefix + "_End", new Rect(leftCap + middleWidth, 0, width - leftCap - middleWidth, source.rect.height));
            Tile(startSprite, "Palace start", false);
            for (int i = 0; i < repeats; i++) Tile(middleSprite, "Scenery " + (i + 1).ToString("00"), i % 2 == 1);
            Tile(endSprite, "Palace destination", false);
            background.enabled = false;
            void Tile(Sprite sprite, string name, bool mirror)
            {
                var item = new GameObject(name); item.transform.SetParent(tileRoot, false);
                float w = sprite.bounds.size.x * scale;
                item.transform.position = new Vector3(cursor + w * 0.5f, background.transform.position.y, 5);
                var visual = item.AddComponent<SpriteRenderer>(); visual.sprite = sprite;
                visual.sortingLayerName = "Default"; visual.sortingOrder = -1000; visual.flipX = mirror;
                cursor += w;
            }
            float start = phase == 1 ? -7.7f : -5.5f;
            float end = cursor - (phase == 1 ? 2 : 2.8f);
            float length = end - start;
            var flow = Object.FindAnyObjectByType<LevelFlowController>();
            var flowData = new SerializedObject(flow);
            var bounds = flowData.FindProperty("cameraBounds").rectValue;
            bounds.xMin = left + 0.05f; bounds.xMax = cursor - 0.05f;
            flowData.FindProperty("cameraBounds").rectValue = bounds;
            var spawn = (Transform)flowData.FindProperty("initialSpawn").objectReferenceValue;
            spawn.position = new Vector3(start, 0.72f, 0);
            Object.FindAnyObjectByType<PlayerController2D>().transform.position = spawn.position;
            flowData.ApplyModifiedPropertiesWithoutUndo();
            var follow = Camera.main.GetComponent<CameraFollow2D>(); follow.ConfigureBounds(bounds);
            var exit = GameObject.Find("Level Exit"); exit.transform.position = new Vector3(end, 1, 0);
            exit.GetComponent<SpriteRenderer>().enabled = false;
            Set(flow.Definition, "requiredItems", 16 + phase * 2);

            var floor = GameObject.Find("Ground Left");
            float floorMin = start - 3.5f, floorMax = end + 3;
            floor.transform.position = new Vector3((floorMin + floorMax) * 0.5f, -0.5f, 0);
            floor.transform.localScale = new Vector3(floorMax - floorMin, 1, 1);
            foreach (string name in new[] { "Ground Right", "Chase test ground", "Village Solid Ground" })
                GameObject.Find(name).GetComponent<Collider2D>().enabled = false;
            var fall = GameObject.Find("Fall damage zone");
            fall.transform.position = new Vector3((floorMin + floorMax) * 0.5f, -7, 0);
            fall.transform.localScale = new Vector3(floorMax - floorMin + 30, 2, 1);

            var originalHerbs = Object.FindObjectsByType<Collectible2D>().Where(c => Field(c, "itemCount").intValue > 0).OrderBy(c => c.name).ToArray();
            var originalHealing = Object.FindObjectsByType<Collectible2D>().Where(c => Field(c, "healingLives").intValue > 0).OrderBy(c => c.name).ToArray();
            var originalEnergy = Object.FindObjectsByType<Collectible2D>().Where(c => Field(c, "energyAmount").floatValue > 0).OrderBy(c => c.name).ToArray();
            var platforms = new[] { GameObject.Find("Platform Low"), GameObject.Find("Platform High"), GameObject.Find("Climb Exit Platform") };
            var originalEnemies = Object.FindObjectsByType<EnemyContact2D>().OrderBy(e => e.name).ToArray();
            var originalCheckpoint = Object.FindAnyObjectByType<Checkpoint2D>();
            var hazards = Object.FindObjectsByType<DamageSource2D>().Where(h => !Field(h, "returnToCheckpoint").boolValue).OrderBy(h => h.name).ToArray();
            int herbIndex = 0, platformIndex = 0, enemyIndex = 0, healIndex = 0, energyIndex = 0;
            for (int section = 0; section < 4; section++)
            {
                float sectionStart = start + length * section / 4;
                Transform parent = sections[section];
                for (int cell = 0; cell < 6; cell++)
                {
                    float x = sectionStart + 18 + cell * (length / 4 - 34) / 5;
                    bool elevated = cell == 1 || cell == 4;
                    GameObject platform = platformIndex < platforms.Length ? platforms[platformIndex] : Object.Instantiate(platforms[0], parent);
                    platform.name = platformIndex < platforms.Length ? platform.name : "Wood platform " + platformIndex;
                    platform.transform.position = new Vector3(elevated ? x : x - 9, elevated ? 1.2f : 0.9f, 0);
                    platformIndex++;
                    var herb = herbIndex < originalHerbs.Length ? originalHerbs[herbIndex].gameObject : Prefab("HerbCollectible", parent);
                    herb.transform.position = new Vector3(x, elevated ? 2.0f : 0.55f, 0); herbIndex++;
                    // Optional higher footholds add vertical exploration without gating the main path.
                    if (cell == 3 || section == 2 && cell == 0)
                    {
                        var high = Object.Instantiate(platforms[1], parent);
                        high.name = "Upper optional platform";
                        high.transform.position = new Vector3(x - 5, 2.8f, 0);
                    }
                }
                // Two ground encounters per section; final phases include flying patrols off the floor.
                for (int encounter = 0; encounter < 2; encounter++)
                {
                    float x = sectionStart + length / 4 * (encounter == 0 ? 0.32f : 0.78f);
                    var enemy = enemyIndex < originalEnemies.Length ? originalEnemies[enemyIndex].gameObject :
                        Prefab(phase == 0 || section == 0 ? "SlowGroundEnemy" : "FastGroundEnemy", parent);
                    bool air = enemy.GetComponent<AirPatrolEnemy2D>() != null;
                    enemy.transform.position = new Vector3(x, air ? 2.8f : 0.6f, 0); enemyIndex++;
                    var heal = healIndex < originalHealing.Length ? originalHealing[healIndex].gameObject : Prefab("ChocolateCollectible", parent);
                    // The second recovery lies on the reachable low-platform route,
                    // before stepping off toward the late patrol, rather than beyond it.
                    float recoveryX = sectionStart + 18 + 4 * (length / 4 - 34) / 5 + 0.6f;
                    heal.transform.position = encounter == 0 ? new Vector3(x + 9, 0.65f, 0) : new Vector3(recoveryX, 2.0f, 0);
                    healIndex++;
                }
                if (phase > 0 && (section == 1 || section == 2))
                {
                    var air = Prefab("AirPatrolEnemy", parent);
                    air.transform.position = new Vector3(sectionStart + length / 8, 2.8f, 0);
                }
                var vial = energyIndex < originalEnergy.Length ? originalEnergy[energyIndex].gameObject : Prefab("EnergyVialCollectible", parent);
                vial.transform.position = new Vector3(sectionStart + length / 8 + 8, 0.65f, 0); energyIndex++;
                if (section < 3)
                {
                    var checkpoint = section == 0 ? originalCheckpoint.gameObject : Object.Instantiate(originalCheckpoint.gameObject, parent);
                    checkpoint.name = section == 0 ? checkpoint.name : "Checkpoint " + (section + 1);
                    checkpoint.transform.position = new Vector3(start + length * (section + 1) / 4, 0.6f, 0);
                    var recovery = Prefab("ChocolateCollectible", parent);
                    recovery.name = "Checkpoint recovery chocolate";
                    recovery.transform.position = checkpoint.transform.position + new Vector3(5, 0.05f, 0);
                }
                GameObject hazard = section < hazards.Length ? hazards[section].gameObject : Object.Instantiate(hazards[0].gameObject, parent);
                hazard.name = section < hazards.Length ? hazard.name : "Danger obstacle " + (section + 1);
                hazard.transform.position = new Vector3(sectionStart + length / 4 * 0.58f, 0.25f, 0);
            }
            // Existing ladder remains usable as an optional vertical detour in the challenge block.
            GameObject.Find("Climb Area - W S").transform.position = new Vector3(start + length * 0.61f, 2.5f, 0);
            var landing = Object.Instantiate(platforms[1], sections[2]);
            landing.name = "Ladder exit platform";
            landing.transform.position = new Vector3(start + length * 0.61f + 2.2f, 4.0f, 0);
            var audio = Object.FindAnyObjectByType<GameAudio>();
            SetArray(audio, "collectibles", Object.FindObjectsByType<Collectible2D>());
            SetArray(audio, "enemies", Object.FindObjectsByType<EnemyContact2D>());
            EditorUtility.SetDirty(flow.Definition);
            Debug.Log($"Phase {phase + 1}: route {length:F2} units; spawn={start:F2}, checkpoints=" +
                $"{start + length * .25f:F2}/{start + length * .5f:F2}/{start + length * .75f:F2}, exit={end:F2}; 24 herbs, goal={16 + phase * 2}.");
        }

        private static Sprite Segment(Sprite source, string name, Rect rect)
        {
            string path = ArtFolder + "/" + name + ".asset";
            var sprite = AssetDatabase.LoadAssetAtPath<Sprite>(path);
            if (sprite != null && sprite.rect == rect) return sprite;
            sprite = Sprite.Create(source.texture, rect, Vector2.one * 0.5f, source.pixelsPerUnit, 0, SpriteMeshType.FullRect);
            sprite.name = name; AssetDatabase.CreateAsset(sprite, path); return sprite;
        }
        private static GameObject Prefab(string name, Transform parent)
        {
            var prefab = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Prefabs/" + name + ".prefab");
            return (GameObject)PrefabUtility.InstantiatePrefab(prefab, parent);
        }
        private static SerializedProperty Field(Object source, string field) => new SerializedObject(source).FindProperty(field);
        private static void Set(Object source, string field, int value)
        {
            var data = new SerializedObject(source); data.FindProperty(field).intValue = value;
            data.ApplyModifiedPropertiesWithoutUndo(); EditorUtility.SetDirty(source);
        }
        private static void SetArray<T>(Object source, string field, T[] objects) where T : Object
        {
            var data = new SerializedObject(source); var array = data.FindProperty(field); array.arraySize = objects.Length;
            for (int i = 0; i < objects.Length; i++) array.GetArrayElementAtIndex(i).objectReferenceValue = objects[i];
            data.ApplyModifiedPropertiesWithoutUndo();
        }
    }
}
