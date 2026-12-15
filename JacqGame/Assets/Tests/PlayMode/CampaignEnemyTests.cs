#if UNITY_EDITOR
using System.Collections;
using JacqGame.Core;
using JacqGame.Health;
using JacqGame.Player;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;
using Object = UnityEngine.Object;

namespace JacqGame.Tests
{
    public sealed class CampaignEnemyTests
    {
        private GameObject rig;
        [SetUp] public void Setup() { Time.timeScale=1;rig=new GameObject("Campaign enemy arena"); }
        [UnityTearDown] public IEnumerator Cleanup() { Object.Destroy(rig); Time.timeScale=1;yield return null; }
        private GameObject Spawn(string name, Vector2 position)
        {
            return Object.Instantiate(UnityEditor.AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Prefabs/"+name+".prefab"),position,Quaternion.identity,rig.transform);
        }
        [UnityTest]
        public IEnumerator GroundVariantsUseRelativeDistanceAndDifferentSpeeds()
        {
            var floor=new GameObject("Patrol floor");floor.transform.SetParent(rig.transform);
            floor.transform.position=new Vector3(-100,-0.5f,0);floor.AddComponent<BoxCollider2D>().size=new Vector2(30,1);
            var slow=Spawn("SlowGroundEnemy",new Vector2(-104,0.6f)).GetComponent<Rigidbody2D>();
            var fast=Spawn("FastGroundEnemy",new Vector2(-96,0.6f)).GetComponent<Rigidbody2D>();
            yield return new WaitForSeconds(0.4f);
            Assert.That(slow.GetComponentInChildren<SpriteRenderer>().sprite.name, Is.EqualTo("BoarWalk"));
            Assert.That(fast.GetComponentInChildren<SpriteRenderer>().sprite.name, Is.EqualTo("ImperialDogRun"));
            Assert.That(fast.position.x+96, Is.GreaterThan((slow.position.x+104)*2));
            for(int i=0;i<110;i++)
            {
                yield return new WaitForFixedUpdate();
                Assert.That(slow.position.x,Is.InRange(-106.05f,-101.95f));
                Assert.That(fast.position.x,Is.InRange(-98.55f,-93.45f));
            }
        }
        [UnityTest]
        public IEnumerator AirPatrolNeedsNoFloorAndStopsWhenDefeated()
        {
            var enemy=Spawn("AirPatrolEnemy",new Vector2(-100,3));var body=enemy.GetComponent<Rigidbody2D>();
            yield return new WaitForSeconds(0.3f);Assert.That(body.position.x,Is.GreaterThan(-100));
            for(int i=0;i<80;i++)
            {
                yield return new WaitForFixedUpdate();Assert.That(body.position.x,Is.InRange(-102.05f,-97.95f));
                Assert.That(body.position.y,Is.EqualTo(3).Within(0.01f));
            }
            var art = enemy.GetComponentInChildren<SpriteRenderer>();
            Assert.That(art.sprite.name, Is.EqualTo("RavenFly"));
            // Defeat through the existing real contact/stomp path.
            var session=new GameObject("Air contact session").AddComponent<GameSession>();session.NewGame();
            var player=Spawn("SandboxPlayer",body.position+Vector2.up*1.2f);
            player.GetComponent<PlayerLifeController>().Initialize(session,body.position);
            player.GetComponent<Rigidbody2D>().linearVelocity=Vector2.down*5;
            float deadline=Time.time+2;
            while(!enemy.GetComponent<EnemyContact2D>().IsDefeated && Time.time<deadline)yield return new WaitForFixedUpdate();
            Assert.That(enemy.GetComponent<EnemyContact2D>().IsDefeated,Is.True);
            Assert.That(art.enabled, Is.True);
            Assert.That(art.sprite.name, Is.EqualTo("RavenDefeated"));
            Assert.That(enemy.GetComponent<BoxCollider2D>().enabled, Is.False);
            Vector2 stopped=body.position;yield return new WaitForSeconds(0.2f);Assert.That(body.position,Is.EqualTo(stopped));
            yield return new WaitForSeconds(0.5f);
            Assert.That(art.enabled, Is.False);
            Object.Destroy(session.gameObject);
        }
        [UnityTest]
        public IEnumerator ConfigurableContactDamageChargesOncePerImpact()
        {
            var session=new GameObject("Damage amount session").AddComponent<GameSession>();session.NewGame();
            var player=Spawn("SandboxPlayer",new Vector2(-100,0.72f));var life=player.GetComponent<PlayerLifeController>();life.Initialize(session,player.transform.position);
            var enemy=Spawn("AirPatrolEnemy",new Vector2(-100,0.72f));enemy.GetComponent<AirPatrolEnemy2D>().enabled=false;
            var data=new UnityEditor.SerializedObject(enemy.GetComponent<EnemyContact2D>());data.FindProperty("contactDamage").intValue=2;data.ApplyModifiedPropertiesWithoutUndo();
            int events=0;life.Damaged+=()=>events++;
            yield return new WaitForSeconds(0.12f);
            Assert.That(session.Lives,Is.EqualTo(1));Assert.That(events,Is.EqualTo(1));
            Assert.That(life.TakeDamage(player.transform.position,false,2),Is.False);
            Assert.That(session.Lives,Is.EqualTo(1));Object.Destroy(session.gameObject);
        }
    }
}
#endif
