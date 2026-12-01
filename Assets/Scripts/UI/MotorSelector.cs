using System;
using UnityEngine.UIElements;

namespace WegInside
{
    sealed class MotorSelector : IDisposable
    {
        readonly VisualElement experience, menu;
        readonly Button trigger;
        readonly Label category;
        readonly MotorCatalogController controller;
        bool open;

        public MotorSelector(VisualElement root, MotorCatalogController controller)
        {
            this.controller = controller;
            experience = root.Q("experience");
            trigger = root.Q<Button>("motor-selector");
            category = root.Q<Label>("motor-category");
            menu = new VisualElement { name = "motor-menu" };
            menu.AddToClassList("motor-menu");
            menu.style.display = DisplayStyle.None;
            foreach (var motor in controller.Catalog.Motors)
            {
                if (!motor || !controller.Catalog.TryGet(motor.Id,out _)) continue;
                string id = motor.Id;
                var choice = new Button(() => Choose(id)) { text = motor.DisplayName, name = "motor-"+id };
                choice.AddToClassList("component");
                menu.Add(choice);
            }
            experience.Add(menu);
            trigger.clicked += Toggle;
            experience.RegisterCallback<PointerDownEvent>(CloseOnOutside,TrickleDown.TrickleDown);
            experience.RegisterCallback<KeyDownEvent>(CloseOnEscape,TrickleDown.TrickleDown);
            experience.RegisterCallback<GeometryChangedEvent>(Reposition);
        }

        public void Render()
        {
            var active = controller.ActiveDefinition;
            if (!active) return;
            trigger.text = active.DisplayName + "  ▾";
            category.text = active.Category;
            foreach (var choice in menu.Children()) choice.EnableInClassList("selected",choice.name == "motor-"+active.Id);
        }

        public bool Contains(UnityEngine.Vector2 point) => open && menu.worldBound.Contains(point);

        void Choose(string id)
        {
            controller.TrySelect(id);
            SetOpen(false);
            trigger.Focus();
        }

        void Toggle() => SetOpen(!open);

        void SetOpen(bool visible)
        {
            open = visible;
            menu.style.display = visible ? DisplayStyle.Flex : DisplayStyle.None;
            if (open) Reposition(null);
        }

        void Reposition(GeometryChangedEvent _)
        {
            if (!open) return;
            menu.style.left = trigger.worldBound.xMin - experience.worldBound.xMin;
            menu.style.top = trigger.parent.worldBound.yMax - experience.worldBound.yMin + 2;
        }

        void CloseOnOutside(PointerDownEvent evt)
        {
            if (open && evt.target is VisualElement target && !menu.Contains(target) && !trigger.Contains(target))
                SetOpen(false);
        }

        void CloseOnEscape(KeyDownEvent evt)
        {
            if (!open || evt.keyCode != UnityEngine.KeyCode.Escape) return;
            SetOpen(false);
            trigger.Focus();
            evt.StopPropagation();
        }

        public void Dispose()
        {
            trigger.clicked -= Toggle;
            experience.UnregisterCallback<PointerDownEvent>(CloseOnOutside,TrickleDown.TrickleDown);
            experience.UnregisterCallback<KeyDownEvent>(CloseOnEscape,TrickleDown.TrickleDown);
            experience.UnregisterCallback<GeometryChangedEvent>(Reposition);
            menu.RemoveFromHierarchy();
        }
    }
}
