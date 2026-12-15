#if UNITY_EDITOR
using System.Collections;
using System.Linq;
using JacqGame.Collectibles;
using JacqGame.Core;
using JacqGame.Health;
using JacqGame.Levels;
using JacqGame.Player;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.LowLevel;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;
using UnityEngine.UI;
using Object = UnityEngine.Object;

namespace JacqGame.Tests
{
    public sealed class CampaignTests
    {
        private static readonly string[] Paths = { "Assets/Scenes/Campaign/PalaceInvestigation.unity", "Assets/Scenes/Campaign/OutsideExploration.unity", "Assets/Scenes/Campaign/PalaceReturn.unity" };
        private LevelFlowController flow;
        private GameSession session;
        private Keyboard keyboard;
        private InputSettings originalSettings;
        private PlayerLifeController Life => Object.FindAnyObjectByType<PlayerLifeController>();
        [UnitySetUp]
        public IEnumerator Setup()
        {
            if (Application.isBatchMode)
            {
                // Headless Editor has no focused Game view for the simulated keyboard.
                originalSettings = InputSystem.settings;
                var settings = Object.Instantiate(originalSettings);
                settings.editorInputBehaviorInPlayMode = InputSettings.EditorInputBehaviorInPlayMode.AllDeviceInputAlwaysGoesToGameView;
                settings.backgroundBehavior = InputSettings.BackgroundBehavior.IgnoreFocus;
                InputSystem.settings = settings;
            }
            foreach (var old in Object.FindObjectsByType<GameSession>()) Object.Destroy(old.gameObject);
            Time.timeScale = 1; yield return null;
            yield return SceneManager.LoadSceneAsync(Paths[0]); yield return null;
            flow = Object.FindAnyObjectByType<LevelFlowController>(); session = flow.Session;
        }
        [UnityTearDown]
        public IEnumerator Cleanup()
        {
            if (keyboard != null && keyboard.added) InputSystem.RemoveDevice(keyboard);
            if (originalSettings != null)
            {
                var temporary = InputSystem.settings;
                InputSystem.settings = originalSettings;
                Object.Destroy(temporary);
                originalSettings = null;
            }
            var old = SceneManager.GetActiveScene(); var empty = SceneManager.CreateScene("After campaign tests");
            SceneManager.SetActiveScene(empty); yield return SceneManager.UnloadSceneAsync(old);
            if (session != null) Object.Destroy(session.gameObject); Time.timeScale = 1; yield return null;
        }
        private IEnumerator Reload(LevelFlowController previous)
        {
            float deadline = Time.realtimeSinceStartup + 10;
            do { yield return null; flow = Object.FindAnyObjectByType<LevelFlowController>(); Assert.That(Time.realtimeSinceStartup, Is.LessThan(deadline)); }
            while (flow == null || flow == previous || flow.IsLoading);
            yield return null;
        }
        private IEnumerator StartGame()
        {
            var previous = flow; flow.StartGame(); yield return Reload(previous); yield return new WaitForSeconds(0.1f);
        }
        private IEnumerator Next()
        {
            session.Collect(flow.Objective.Required, flow.Objective.Required);
            var previous = flow;
            Life.GetComponent<PlayerController2D>().Teleport(GameObject.Find("Level Exit").transform.position); Physics2D.SyncTransforms();
            yield return Reload(previous);
        }
        [UnityTest]
        public IEnumerator CampaignVialsAreWalkableAndRedBlocksAreInactive()
        {
            var panel = GameObject.Find("Session Panel");
            Assert.That(panel.GetComponent<Image>().sprite.name, Is.EqualTo("PalaceFrame"));
            Assert.That(panel.GetComponentInChildren<Text>().font.name, Does.Contain("Spectral"));
            yield return StartGame();
            keyboard = InputSystem.AddDevice<Keyboard>("Potion test");
            for (int i = 0; i < 3; i++)
            {
                if (i > 0) yield return Next();
                var vials = Object.FindObjectsByType<Collectible2D>().Where(c =>
                    new UnityEditor.SerializedObject(c).FindProperty("energyAmount").floatValue > 0).ToArray();
                Assert.That(vials.Length, Is.EqualTo(4));
                foreach (var danger in Object.FindObjectsByType<DamageSource2D>())
                    Assert.That(new UnityEditor.SerializedObject(danger).FindProperty("returnToCheckpoint").boolValue, Is.True);
                var energy = Life.GetComponent<PlayerEnergy>();
                foreach (var vial in vials)
                {
                    var point = vial.transform.position;
                    Life.GetComponent<PlayerController2D>().Teleport(new Vector2(point.x - 2, 0.72f));
                    Physics2D.SyncTransforms();
                    energy.Refill();
                    energy.Tick(3, true);
                    Assert.That(energy.Current, Is.LessThan(60));
                    InputSystem.QueueStateEvent(keyboard, new KeyboardState(Key.D));
                    float deadline = Time.time + 1;
                    while (vial.gameObject.activeSelf && Time.time < deadline) yield return null;
                    InputSystem.QueueStateEvent(keyboard, new KeyboardState());
                    yield return null;
                    Assert.That(vial.gameObject.activeSelf, Is.False, $"Level {i+1}, vial at {point}");
                    Assert.That(energy.Current, Is.GreaterThanOrEqualTo(80));
                }
            }
        }

        [UnityTest]
        public IEnumerator CompleteSequenceUsesConfiguredCharactersAndWinsOnlyOnThird()
        {
            yield return StartGame();
            string[] characters = { "Maomao", "Jinshi", "Maomao" };
            int totalScore = 0;
            for (int i = 0; i < 3; i++)
            {
                Assert.That(SceneManager.GetActiveScene().path, Is.EqualTo(Paths[i]));
                Assert.That(Life.GetComponent<CharacterAppearance>().Definition.DisplayName, Is.EqualTo(characters[i]));
                Assert.That(Life.GetComponent<PlayerEnergy>().Current, Is.EqualTo(100));
                Assert.That(session.LevelItems, Is.Zero); Assert.That(flow.Objective.Progress, Is.Zero);
                int required = flow.Definition.RequiredItems;
                Assert.That(flow.Objective.Required, Is.EqualTo(required));
                string ingredient = new[] { "ERVAS", "FLORES", "RAÍZES" }[i];
                Assert.That(GameObject.Find("Objective progress").GetComponent<Text>().text,
                    Does.StartWith($"{ingredient}  0/{required}"));
                Assert.That(Object.FindObjectsByType<AudioSource>().Any(source =>
                    source.loop && source.clip != null && source.clip.name == "GardenAtDawn"), Is.True);
                flow.CompleteLevel(); yield return null;
                Assert.That(session.IsLevelCommitted, Is.False, "Exit cannot bank or advance before the objective.");
                session.Collect(100 * required, required); totalScore += 100 * required;
                if (i < 2)
                {
                    var previous = flow; Life.GetComponent<PlayerController2D>().Teleport(GameObject.Find("Level Exit").transform.position);
                    Physics2D.SyncTransforms(); yield return Reload(previous);
                    Assert.That(session.State, Is.EqualTo(SessionState.Playing));
                }
                else
                {
                    Life.GetComponent<PlayerController2D>().Teleport(GameObject.Find("Level Exit").transform.position); Physics2D.SyncTransforms();
                    yield return new WaitForSecondsRealtime(0.15f);
                    Assert.That(session.State, Is.EqualTo(SessionState.Playing));
                    Assert.That(GameObject.Find("Story prompt").GetComponent<Text>().text,
                        Is.EqualTo("Pressione E para preparar o antídoto"));
                    flow.CompleteLevel();
                    Assert.That(session.IsLevelCommitted, Is.False);
                    keyboard = InputSystem.AddDevice<Keyboard>("Preparation test");
                    InputSystem.QueueStateEvent(keyboard, new KeyboardState(Key.E));
                    yield return null;
                    yield return null;
                    Assert.That(session.State, Is.EqualTo(SessionState.Victory));
                    Assert.That(GameObject.Find("Antidote").GetComponent<Image>().sprite.name, Is.EqualTo("Antidote"));
                    Assert.That(GameObject.Find("Antidote result").GetComponentInChildren<Text>().text,
                        Does.Contain("salvaram a pessoa envenenada"));
                    Assert.That(flow.Objective.Progress, Is.EqualTo(required));
                    Assert.That(session.Score, Is.EqualTo(totalScore));
                    flow.CompleteLevel(); Assert.That(session.Score, Is.EqualTo(totalScore));
                }
            }
        }
        [UnityTest]
        public IEnumerator FinaleRequiresLocalRootsAndPreparationAtBench()
        {
            yield return StartGame();
            yield return Next();
            yield return Next();
            var npc = GameObject.Find("Jinshi NPC");
            Assert.That(npc.GetComponent<Collider2D>(), Is.Null);
            Assert.That(npc.GetComponent<SpriteRenderer>().sprite.name, Is.EqualTo("Jinshi_Idle"));
            var motor = Life.GetComponent<PlayerController2D>();
            var prompt = GameObject.Find("Story prompt").GetComponent<Text>();
            motor.Teleport(npc.transform.position + Vector3.up);
            yield return null;
            Assert.That(prompt.text, Does.Contain("flores"));
            session.Collect(1900, 19);
            motor.Teleport(GameObject.Find("Level Exit").transform.position);
            yield return null;
            Assert.That(prompt.text, Does.Contain("Falta 1 raiz"));
            keyboard = InputSystem.AddDevice<Keyboard>("Blocked preparation");
            InputSystem.QueueStateEvent(keyboard, new KeyboardState(Key.E));
            yield return null;
            yield return null;
            Assert.That(session.State, Is.EqualTo(SessionState.Playing));
            InputSystem.QueueStateEvent(keyboard, new KeyboardState());
            motor.Teleport(npc.transform.position + Vector3.up);
            session.Collect(100, 1);
            yield return null;
            InputSystem.QueueStateEvent(keyboard, new KeyboardState(Key.E));
            yield return null;
            yield return null;
            Assert.That(session.IsLevelCommitted, Is.False);
            Assert.That(session.State, Is.EqualTo(SessionState.Playing));
        }

        [UnityTest]
        public IEnumerator ObjectiveCountsActualHerbsAndHudReportsProgress()
        {
            yield return StartGame();
            var herb = Object.FindObjectsByType<Collectible2D>().Where(c=>new UnityEditor.SerializedObject(c).FindProperty("itemCount").intValue>0)
                .OrderBy(c=>c.transform.position.x).First();
            Life.GetComponent<PlayerController2D>().Teleport(herb.transform.position); Physics2D.SyncTransforms();
            yield return new WaitForSeconds(0.15f);
            Assert.That(flow.Objective.Progress, Is.EqualTo(1));
            Assert.That(GameObject.Find("Objective progress").GetComponent<Text>().text, Does.Contain("1/" + flow.Objective.Required));
            session.AddScore(200); session.Heal(1); Life.GetComponent<PlayerEnergy>().Restore(40);
            Assert.That(flow.Objective.Progress, Is.EqualTo(1));
            Assert.That(flow.CanCompleteLevel, Is.False);
        }
        [UnityTest]
        public IEnumerator RestartSecondLevelRetainsJinshiAndBankedScoreButResetsObjective()
        {
            yield return StartGame(); session.Collect(300,flow.Objective.Required);
            var previous = flow; flow.CompleteLevel(); yield return Reload(previous);
            session.Collect(100,1); Life.SetCheckpoint(new Vector2(7.5f,1.6f));
            Life.TakeDamage(Life.transform.position,true);
            previous = flow; flow.RestartLevel(); yield return Reload(previous);
            Assert.That(SceneManager.GetActiveScene().path, Is.EqualTo(Paths[1]));
            Assert.That(Life.GetComponent<CharacterAppearance>().Definition.DisplayName, Is.EqualTo("Jinshi"));
            Assert.That(session.Score, Is.EqualTo(300)); Assert.That(session.LevelItems, Is.Zero);
            Assert.That(session.Lives, Is.EqualTo(2)); Assert.That(flow.Objective.Progress, Is.Zero);
            Assert.That(Life.RespawnPoint, Is.EqualTo((Vector2)GameObject.Find("Initial Spawn").transform.position));
            previous = flow; flow.ReturnToMenu(); yield return Reload(previous);
            Assert.That(session.State, Is.EqualTo(SessionState.Menu)); Assert.That(SceneManager.GetActiveScene().path, Is.EqualTo(Paths[0]));
            yield return StartGame(); Assert.That(session.Lives, Is.EqualTo(3)); Assert.That(session.Score, Is.Zero);
        }
        [UnityTest]
        public IEnumerator JinshiReusesPhysicsEnergyAndAllFivePoses()
        {
            yield return StartGame(); yield return Next(); yield return new WaitForSeconds(0.15f);
            var body = Life.GetComponent<Rigidbody2D>(); var visual = Life.GetComponentInChildren<SpriteRenderer>();
            Assert.That(Life.GetComponent<CapsuleCollider2D>().size, Is.EqualTo(new Vector2(0.8f,1.4f)));
            Assert.That(body.gravityScale, Is.EqualTo(3)); Assert.That(body.mass, Is.EqualTo(1));
            Assert.That(visual.sprite.name, Is.EqualTo("Jinshi_Idle"));
            keyboard = InputSystem.AddDevice<Keyboard>("Jinshi test controls");
            yield return Keys(Key.D); Assert.That(visual.sprite.name, Is.EqualTo("Jinshi_Walk"));
            yield return Keys(Key.D,Key.LeftShift); Assert.That(visual.sprite.name, Is.EqualTo("Jinshi_Run"));
            Assert.That(Life.GetComponent<PlayerEnergy>().Current, Is.LessThan(100));
            yield return Keys(Key.A); Assert.That(visual.flipX, Is.True);
            yield return Keys(Key.Space); Assert.That(visual.sprite.name, Is.EqualTo("Jinshi_Jump"));
            Life.TakeDamage(Life.transform.position + Vector3.right);
            yield return new WaitForSeconds(0.08f); Assert.That(visual.sprite.name, Is.EqualTo("Jinshi_Hurt"));
        }
        private IEnumerator Keys(params Key[] keys)
        {
            InputSystem.QueueStateEvent(keyboard,new KeyboardState(keys)); yield return null;
            for (int i=0;i<3;i++) { yield return new WaitForFixedUpdate(); yield return null; }
        }
        [UnityTest]
        public IEnumerator ExtendedRoutesHaveContinuousFloorAndDistributedProgression()
        {
            for (int phase = 0; phase < 3; phase++)
            {
                if (phase > 0) { yield return SceneManager.LoadSceneAsync(Paths[phase]); yield return null; }
                var level = Object.FindAnyObjectByType<LevelFlowController>();
                float start = GameObject.Find("Initial Spawn").transform.position.x;
                float end = GameObject.Find("Level Exit").transform.position.x;
                Assert.That(end - start, Is.InRange(700, 820));
                var checkpoints = Object.FindObjectsByType<Checkpoint2D>().OrderBy(c=>c.transform.position.x).ToArray();
                Assert.That(checkpoints.Length, Is.EqualTo(3));
                for(int i=0;i<3;i++) Assert.That(checkpoints[i].transform.position.x,
                    Is.EqualTo(Mathf.Lerp(start,end,(i+1)/4f)).Within(0.05f));
                var herbs = Object.FindObjectsByType<Collectible2D>().Where(c=>new UnityEditor.SerializedObject(c).FindProperty("itemCount").intValue>0).ToArray();
                Assert.That(herbs.Length, Is.EqualTo(24));
                if (phase == 2)
                {
                    int index = 0;
                    foreach (var root in herbs.OrderBy(c => c.transform.position.x))
                    {
                        var sprite = root.transform.Find("Village Visual").GetComponent<SpriteRenderer>().sprite;
                        Assert.That(sprite.name, Is.EqualTo($"Root{index++ % 4 + 1:00}"));
                        Assert.That(new UnityEditor.SerializedObject(root).FindProperty("points").intValue, Is.EqualTo(100));
                    }
                }
                var recovery = Object.FindObjectsByType<Collectible2D>().Where(c=>new UnityEditor.SerializedObject(c).FindProperty("healingLives").intValue>0).ToArray();
                Assert.That(recovery.Length, Is.EqualTo(11));
                foreach(var checkpoint in checkpoints)
                    Assert.That(recovery.Any(c=>Mathf.Abs(c.transform.position.x-checkpoint.transform.position.x-5)<0.1f && c.transform.position.y<1), Is.True,
                        "Checkpoint needs reachable ground recovery before the next encounter.");
                Assert.That(level.Objective.Required, Is.EqualTo(16 + phase * 2));
                var foes = Object.FindObjectsByType<EnemyContact2D>();
                var sprites = foes.Select(e => e.GetComponentInChildren<EnemyVisual2D>()
                    .GetComponent<SpriteRenderer>().sprite.name).ToArray();
                Assert.That(sprites.Count(n => n.StartsWith("Boar")), Is.EqualTo(new[] { 8, 1, 0 }[phase]));
                Assert.That(sprites.Count(n => n.StartsWith("ImperialDog")), Is.EqualTo(new[] { 0, 6, 7 }[phase]));
                Assert.That(sprites.Count(n => n == "RavenFly"), Is.EqualTo(phase == 0 ? 0 : 3));
                for(int section=0;section<4;section++)
                {
                    float min=Mathf.Lerp(start,end,section/4f), max=Mathf.Lerp(start,end,(section+1)/4f);
                    Assert.That(herbs.Count(c=>c.transform.position.x>=min && c.transform.position.x<max),Is.EqualTo(6));
                    Assert.That(Object.FindObjectsByType<EnemyContact2D>().Count(c=>c.transform.position.x>=min && c.transform.position.x<max),Is.GreaterThanOrEqualTo(2));
                    Assert.That(recovery.Count(c=>c.transform.position.x>=min && c.transform.position.x<max && c.transform.position.y>1.5f),Is.EqualTo(1),
                        "Each low-platform route needs recovery before its late patrol.");
                }
                for(float x=start;x<=end;x+=5)
                    Assert.That(Physics2D.RaycastAll(new Vector2(x,0.1f),Vector2.down,0.2f).Any(h=>!h.collider.isTrigger),Is.True,"Missing ground at "+x);
                var motor = Object.FindAnyObjectByType<PlayerController2D>();
                var data = new UnityEditor.SerializedObject(motor);
                Assert.That(data.FindProperty("walkSpeed").floatValue,Is.EqualTo(5));
                Assert.That(data.FindProperty("runSpeed").floatValue,Is.EqualTo(8));
            }
        }
        [Test]
        public void JinshiPngsAreTransparentStandardSizeWithAlignedFeet()
        {
            foreach (string pose in new[] { "Idle","Walk","Run","Jump","Hurt" })
            {
                var image = new Texture2D(2,2); image.LoadImage(System.IO.File.ReadAllBytes("Assets/Sprites/Art/JinshiPlayerPoses/Jinshi_"+pose+".png"));
                Assert.That(image.width, Is.EqualTo(256)); Assert.That(image.height, Is.EqualTo(256));
                var pixels=image.GetPixels32(); int bottom=256;
                for(int y=0;y<256;y++) for(int x=0;x<256;x++) if(pixels[y*256+x].a>0)bottom=Mathf.Min(bottom,y);
                Assert.That(bottom, Is.EqualTo(16)); Assert.That(pixels[0].a, Is.Zero); Object.DestroyImmediate(image);
            }
        }
    }
}
#endif
