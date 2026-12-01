using System.Collections;
using System.Linq;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;
using UnityEngine.UIElements;

namespace WegInside.Tests
{
    public sealed class MotorCatalogExperienceTests
    {
        MotorController motor;
        ExperienceUIController ui;
        MotorCatalogController Catalog => motor.Catalog;

        [UnitySetUp]
        public IEnumerator OpenScene()
        {
            yield return SceneManager.LoadSceneAsync("Assets/Scenes/MotorExperience.unity",LoadSceneMode.Single);
            yield return null;
            motor = Object.FindAnyObjectByType<MotorController>();
            ui = Object.FindAnyObjectByType<ExperienceUIController>();
        }

        MotorPart Part(string id) => motor.Parts.Single(part => part.Data.Id == id);

        [UnityTest]
        public IEnumerator HeaderSelectsAllModelsAndRebuildsInformation()
        {
            Assert.That(Catalog.ActiveDefinition.Id,Is.EqualTo("w22"));
            var original = Part("housing");
            var selector = ui.Root.Q<Button>("motor-selector");
            var menu = ui.Root.Q("motor-menu");
            Submit(selector);
            yield return null;
            Assert.That(menu.resolvedStyle.display,Is.EqualTo(DisplayStyle.Flex));
            Submit(menu.Q<Button>("motor-w50"));
            Assert.That(Catalog.ActiveDefinition.Id,Is.EqualTo("w50"));
            Assert.That(selector.text,Does.StartWith("WEG W50"));
            Assert.That(ui.Root.Q<Label>("intro-description").text,Does.Contain("B3D"));
            Assert.That(ui.Root.Q<Button>("part-air-deflector"),Is.Not.Null);
            var row = ui.Root.Q<Button>("part-air-deflector");
            var deflector = Part("air-deflector");
            Submit(row);
            Assert.That(motor.Selected,Is.SameAs(deflector));
            Assert.That(ui.Root.Q<Label>("part-name").text,Is.EqualTo(deflector.Data.Title));
            var highlight = new MaterialPropertyBlock();
            deflector.GetComponentInChildren<Renderer>().GetPropertyBlock(highlight);
            Assert.That(highlight.isEmpty,Is.False);
            Submit(selector);
            Submit(menu.Q<Button>("motor-w60_ic611"));
            Assert.That(Catalog.ActiveDefinition.Id,Is.EqualTo("w60_ic611"));
            Assert.That(ui.Root.Q<Button>("part-air-deflector"),Is.Null);
            Assert.That(ui.Root.Q<Button>("part-heat-exchanger"),Is.Not.Null);
            Assert.That(ui.Root.Q<Label>("intro-title").text,Does.Contain("W60 IC611"));
            motor.Select(deflector);
            Assert.That(motor.Selected,Is.Null);
            yield return null;
            Assert.That(deflector == null,Is.True);
            var shaft = Part("shaft");
            motor.Select(shaft);
            motor.Select(deflector);
            Assert.That(motor.Selected,Is.SameAs(shaft));
            Assert.That(menu.resolvedStyle.display,Is.EqualTo(DisplayStyle.None));
            Submit(selector);
            Submit(menu.Q<Button>("motor-w22"));
            Assert.That(Part("housing"),Is.SameAs(original));
            Assert.That(Catalog.ActiveDefinition.Id,Is.EqualTo("w22"));
        }

        [UnityTest]
        public IEnumerator RepeatedSwitchesCancelModesAndRemoveOldParts()
        {
            foreach (string id in new[] {"w50","w60_ic611","w22","w60_ic611","w50","w22"})
            {
                var previous = Part("housing");
                motor.ToggleSimulation();
                Assert.That(motor.State.Operation,Is.EqualTo(OperationState.Running));
                if (id != "w50") motor.SetSeparation(.85f);
                motor.SetXRay(true);
                motor.Select(Part("rotor"));
                motor.ToggleIsolation();
                Assert.That(Catalog.TrySelect(id),Is.True);
                Assert.That(motor.State.Assembly,Is.EqualTo(AssemblyState.Assembled));
                Assert.That(motor.State.Operation,Is.EqualTo(OperationState.Paused));
                Assert.That(motor.Rotation.Angle,Is.Zero);
                Assert.That(motor.Selected,Is.Null);
                Assert.That(motor.State.XRay || motor.State.Isolated || motor.HasOperated,Is.False);
                Assert.That(motor.Parts.All(part => part.IsVisible && part.gameObject.activeInHierarchy),Is.True);
                Assert.That(motor.Parts.SelectMany(part => part.GetComponentsInChildren<Renderer>())
                    .All(renderer => renderer.sharedMaterial.name != "Transparent_Housing"),Is.True);
                Assert.That(motor.Parts.All(part => part.transform.localPosition == part.HomePosition),Is.True);
                Assert.That(previous.gameObject.activeInHierarchy,Is.False);
                yield return null;
                Assert.That(Object.FindObjectsByType<MotorPart>().Length,Is.EqualTo(motor.Parts.Count));
            }
        }

        [UnityTest]
        public IEnumerator BothModelsRotateExplodeReassembleAndRestore()
        {
            foreach (string id in new[] {"w50","w60_ic611"})
            {
                Assert.That(Catalog.TrySelect(id),Is.True);
                var spins = id == "w50" ? new[] {"rotor","shaft","fan"}
                    : new[] {"rotor","shaft","internal-fan","external-fan"};
                Assert.That(motor.Parts.Where(part => part.Rotates).Select(part => part.Data.Id),Is.EquivalentTo(spins));
                motor.SetSpeed(.72f);
                motor.ToggleSimulation();
                yield return null;
                yield return null;
                foreach (var part in motor.Parts)
                {
                    var expected = part.HomeRotation * (part.Rotates ? Quaternion.AngleAxis(motor.Rotation.Angle,Vector3.right) : Quaternion.identity);
                    Assert.That(Quaternion.Angle(part.transform.localRotation,expected),Is.LessThan(.1f),part.name);
                }
                Assert.That(motor.Rotation.Angle,Is.GreaterThan(0));
                motor.SetSeparation(.4f,true);
                Assert.That(Part("rotor").transform.localPosition.x,Is.GreaterThan(1));
                Assert.That(motor.State.Assembly,Is.EqualTo(AssemblyState.Exploded));
                Assert.That(motor.State.Operation,Is.EqualTo(OperationState.Paused));
                Assert.That(ui.Root.Q<Button>("run").enabledSelf,Is.False);
                motor.SetSeparation(1,true);
                if (id == "w60_ic611") Assert.That(Part("heat-exchanger").transform.localPosition,Is.EqualTo(Vector3.up*2.85f));
                motor.SetSeparation(0);
                float until = Time.realtimeSinceStartup + 5;
                while (!motor.State.CanRun && Time.realtimeSinceStartup < until) yield return null;
                Assert.That(motor.State.CanRun,Is.True);
                foreach (var part in motor.Parts) Assert.That(part.transform.localPosition,Is.EqualTo(part.HomePosition));
                motor.SetSeparation(.5f,true);
                motor.SetXRay(true);
                Submit(ui.Root.Q<Button>("restore"));
                Assert.That(Catalog.ActiveDefinition.Id,Is.EqualTo(id));
                Assert.That(motor.State.CanRun,Is.True);
                Assert.That(motor.State.XRay,Is.False);
            }
        }

        [UnityTest]
        public IEnumerator XRayAndExchangerIsolationPreserveOriginalMaterials()
        {
            foreach (string id in new[] {"w50","w60_ic611"})
            {
                Assert.That(Catalog.TrySelect(id),Is.True);
                var housing = Part("housing");
                var renderer = housing.GetComponentInChildren<Renderer>();
                var original = renderer.sharedMaterial;
                motor.SetXRay(true);
                Assert.That(renderer.sharedMaterial,Is.Not.SameAs(original));
                Assert.That(Part("rotor").IsVisible,Is.True);
                motor.SetHideExterior(true);
                motor.SetExposeRotor(true);
                Assert.That(housing.IsVisible || Part("stator").IsVisible || Part("windings").IsVisible,Is.False);
                if (id == "w60_ic611")
                {
                    Assert.That(Part("air-ducts").IsVisible,Is.True);
                    Assert.That(Part("cooling-tubes").IsVisible,Is.True);
                    motor.Select(Part("heat-exchanger"));
                    motor.ToggleIsolation();
                    Assert.That(motor.Parts.Where(part => part.IsVisible).Select(part => part.Data.Id),
                        Is.EquivalentTo(new[] {"heat-exchanger","cooling-tubes","air-inlet","air-outlet"}));
                    motor.Select(Part("cooling-tubes"));
                    motor.FocusSelection();
                    Assert.That(motor.Parts.Count(part => part.IsVisible),Is.EqualTo(1));
                    Assert.That(ui.Root.Q<Label>("part-name").text,Is.EqualTo("Tubos de troca térmica"));
                }
                motor.Restore();
                Assert.That(renderer.sharedMaterial,Is.SameAs(original));
                Assert.That(housing.IsVisible,Is.True);
                yield return null;
            }
        }

        [UnityTest]
        public IEnumerator InvalidIdentifiersAndNonFiniteControlsDoNotChangeTheModel()
        {
            Assert.That(Catalog.TrySelect("w60_ic611"),Is.True);
            var original = Catalog.ActiveDefinition;
            foreach (var id in new[] {null,"","W50","inexistente"}) Assert.That(Catalog.TrySelect(id),Is.False);
            foreach (var value in new[] {float.NaN,float.PositiveInfinity,float.NegativeInfinity})
            {
                float speed = motor.Rotation.Speed;
                float opacity = motor.XRay.Opacity;
                motor.SetSpeed(value);
                motor.SetOpacity(value);
                motor.SetSeparation(value,true);
                Assert.That(motor.Rotation.Speed,Is.EqualTo(speed));
                Assert.That(motor.XRay.Opacity,Is.EqualTo(opacity));
                Assert.That(motor.State.Separation,Is.Zero);
                Assert.That(motor.State.Target,Is.Zero);
                Assert.That(Catalog.ActiveDefinition,Is.SameAs(original));
            }
            yield return null;
        }

        static void Submit(Button button)
        {
            Assert.That(button,Is.Not.Null);
            using var submit = NavigationSubmitEvent.GetPooled();
            submit.target = button;
            button.SendEvent(submit);
        }
    }
}
