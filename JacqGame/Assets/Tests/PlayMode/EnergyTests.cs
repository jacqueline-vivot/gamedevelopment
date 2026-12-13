#if UNITY_EDITOR
using System.Collections;
using JacqGame.Core;
using JacqGame.Health;
using JacqGame.Player;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.LowLevel;
using UnityEngine.TestTools;
using Object = UnityEngine.Object;

namespace JacqGame.Tests
{
    public sealed class EnergyTests
    {
        private GameObject rig, player;
        private PlayerEnergy energy;
        private PlayerLifeController life;
        private GameSession session;
        private Keyboard keyboard;
        [UnitySetUp]
        public IEnumerator Setup()
        {
            rig = new GameObject("Energy test arena");
            session = new GameObject("Energy test session").AddComponent<GameSession>(); session.NewGame();
            var prefab = UnityEditor.AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Prefabs/SandboxPlayer.prefab");
            player = Object.Instantiate(prefab, new Vector3(-100, 0.72f, 0), Quaternion.identity, rig.transform);
            energy = player.GetComponent<PlayerEnergy>(); Assert.That(energy, Is.Not.Null);
            life = player.GetComponent<PlayerLifeController>(); life.Initialize(session, new Vector2(-100, 0.72f));
            var floor = new GameObject("Energy test floor"); floor.transform.SetParent(rig.transform);
            floor.transform.position = new Vector3(-100, -0.5f, 0); floor.AddComponent<BoxCollider2D>().size = new Vector2(200, 1);
            keyboard = InputSystem.AddDevice<Keyboard>("Energy test keyboard");
            yield return Keys(); yield return new WaitForSeconds(0.12f);
        }
        [UnityTearDown]
        public IEnumerator Cleanup()
        {
            if (keyboard != null && keyboard.added) InputSystem.RemoveDevice(keyboard);
            Object.Destroy(rig); Object.Destroy(session.gameObject); Time.timeScale = 1; yield return null;
        }
        private IEnumerator Keys(params Key[] keys)
        {
            InputSystem.QueueStateEvent(keyboard, new KeyboardState(keys));
            yield return null; yield return new WaitForFixedUpdate(); yield return null;
            yield return new WaitForFixedUpdate(); yield return null;
        }
        private static void Float(Object target, string field, float value)
        {
            var data = new UnityEditor.SerializedObject(target); data.FindProperty(field).floatValue = value; data.ApplyModifiedPropertiesWithoutUndo();
        }
        [Test]
        public void RatesClampAndExhaustionHasRecoveryThreshold()
        {
            Assert.That(energy.Current, Is.EqualTo(100));
            energy.Tick(2, true); Assert.That(energy.Current, Is.EqualTo(60));
            energy.Tick(100, true); Assert.That(energy.Current, Is.Zero); Assert.That(energy.CanSprint, Is.False);
            energy.Tick(1, false); Assert.That(energy.Current, Is.EqualTo(8)); Assert.That(energy.CanSprint, Is.False);
            energy.Tick(1.5f, false); Assert.That(energy.Current, Is.EqualTo(20)); Assert.That(energy.CanSprint, Is.True);
            energy.Tick(100, false); Assert.That(energy.Current, Is.EqualTo(100));
        }
        [Test]
        public void RecoveryPickupAmountClampsAndRejectsInvalidValues()
        {
            Assert.That(energy.Restore(40), Is.False);
            energy.Tick(4, true); Assert.That(energy.Current, Is.EqualTo(20));
            Assert.That(energy.Restore(40), Is.True); Assert.That(energy.Current, Is.EqualTo(60));
            Assert.That(energy.Restore(500), Is.True); Assert.That(energy.Current, Is.EqualTo(100));
            Assert.That(energy.Restore(-1), Is.False); Assert.That(energy.Restore(float.NaN), Is.False);
            energy.Tick(-1, true); energy.Tick(float.NaN, true); Assert.That(energy.Current, Is.EqualTo(100));
        }
        [UnityTest]
        public IEnumerator EmptyEnergyStillAllowsWalkAndJumpWhileShiftHeld()
        {
            Float(energy, "sprintCostPerSecond", 1000); Float(energy, "recoveryPerSecond", 0);
            yield return Keys(Key.D, Key.LeftShift); yield return new WaitForSeconds(0.25f);
            Assert.That(energy.Current, Is.Zero);
            Assert.That(player.GetComponent<Rigidbody2D>().linearVelocity.x, Is.EqualTo(5).Within(0.1f));
            Assert.That(player.GetComponent<PlayerController2D>().IsRunning, Is.False);
            yield return Keys(Key.D, Key.LeftShift, Key.Space);
            Assert.That(player.GetComponent<Rigidbody2D>().linearVelocity.y, Is.GreaterThan(0));
        }
        [UnityTest]
        public IEnumerator RunningDrainsWalkingAndStandingRecoverPauseFreezes()
        {
            yield return Keys(Key.D, Key.LeftShift); yield return new WaitForSeconds(0.3f);
            float drained = energy.Current; Assert.That(drained, Is.LessThan(98));
            yield return Keys(Key.D); yield return new WaitForSeconds(0.2f);
            Assert.That(energy.Current, Is.GreaterThan(drained));
            yield return Keys(); float walking = energy.Current; yield return new WaitForSeconds(0.2f);
            Assert.That(energy.Current, Is.GreaterThan(walking));
            session.SetState(SessionState.Paused); float paused = energy.Current;
            yield return new WaitForSecondsRealtime(0.15f); Assert.That(energy.Current, Is.EqualTo(paused));
            session.SetState(SessionState.Playing);
        }
        [UnityTest]
        public IEnumerator EnergyVialWaitsAtFullThenRestoresOnceWithoutScore()
        {
            var prefab = UnityEditor.AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Prefabs/EnergyVialCollectible.prefab");
            var item = Object.Instantiate(prefab, player.transform.position, Quaternion.identity, rig.transform);
            yield return new WaitForSeconds(0.12f); Assert.That(item.activeSelf, Is.True);
            energy.Tick(3, true); yield return new WaitForSeconds(0.12f);
            Assert.That(item.activeSelf, Is.False); Assert.That(energy.Current, Is.GreaterThanOrEqualTo(80));
            float recovered = energy.Current; yield return new WaitForSeconds(0.1f);
            Assert.That(energy.Current - recovered, Is.LessThan(2));
            Assert.That(session.Score, Is.Zero); Assert.That(session.Items, Is.Zero);
        }
        [UnityTest]
        public IEnumerator ChocolateHealsOneAndNeverExceedsThree()
        {
            var prefab = UnityEditor.AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Prefabs/ChocolateCollectible.prefab");
            var item = Object.Instantiate(prefab, player.transform.position, Quaternion.identity, rig.transform);
            yield return new WaitForSeconds(0.12f); Assert.That(item.activeSelf, Is.True);
            life.TakeDamage(new Vector2(-101, 0)); player.GetComponent<PlayerController2D>().Teleport(new Vector2(-100, 0.72f));
            yield return new WaitForSeconds(0.15f);
            Assert.That(session.Lives, Is.EqualTo(3)); Assert.That(item.activeSelf, Is.False);
            Assert.That(session.Heal(1), Is.False); Assert.That(session.Score, Is.Zero);
        }
    }
}
#endif
