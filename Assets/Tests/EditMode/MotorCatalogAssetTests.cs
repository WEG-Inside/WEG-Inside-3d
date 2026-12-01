using System.Linq;
using NUnit.Framework;
using UnityEditor;
using UnityEngine;

namespace WegInside.Tests
{
    public sealed class MotorCatalogAssetTests
    {
        [TestCase("w22","Motor_W22",11)]
        [TestCase("w50","Motor_W50",19)]
        [TestCase("w60_ic611","Motor_W60_IC611",22)]
        public void MotorRegistrationsResolveIndependentPersistentParts(string id, string prefabName, int count)
        {
            var catalog = AssetDatabase.LoadAssetAtPath<MotorCatalog>("Assets/Data/MotorCatalog/MotorCatalog.asset");
            Assert.That(catalog,Is.Not.Null);
            Assert.That(catalog.DefaultId,Is.EqualTo("w22"));
            Assert.That(catalog.TryGet(id,out var definition),Is.True);
            Assert.That(AssetDatabase.GetAssetPath(definition.Prefab),Is.EqualTo($"Assets/Prefabs/{prefabName}.prefab"));
            Assert.That(definition.References,Is.Not.Empty);
            var parts = definition.GetComponents();
            Assert.That(parts.Length,Is.EqualTo(count));
            Assert.That(parts.Select(part => part.Data.Id).Distinct().Count(),Is.EqualTo(count));
            foreach (var part in parts)
            {
                Assert.That(AssetDatabase.Contains(part.Data),Is.True,part.name);
                var colliders = part.GetComponentsInChildren<Collider>(true);
                Assert.That(colliders,Is.Not.Empty,part.name);
                foreach (var collider in colliders.OfType<MeshCollider>())
                    Assert.That(collider.sharedMesh.HasPreBakeCollisionMesh(false),Is.True,collider.name);
                Assert.That(part.GetComponentsInChildren<MeshRenderer>(true),Is.Not.Empty,part.name);
                foreach (var mesh in part.GetComponentsInChildren<MeshFilter>(true))
                    Assert.That(AssetDatabase.Contains(mesh.sharedMesh),Is.True,mesh.name);
                foreach (var renderer in part.GetComponentsInChildren<MeshRenderer>(true))
                    Assert.That(AssetDatabase.Contains(renderer.sharedMaterial),Is.True,renderer.name);
            }
        }
    }
}
