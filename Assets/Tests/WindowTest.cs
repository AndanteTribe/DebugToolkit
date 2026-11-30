using System.Linq;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.UIElements;

namespace DebugToolkit.Tests
{
    public class WindowTest : TestBase
    {
        private Button ToggleAll => rootVisualElement.Q<Button>(className: DebugConst.ClassName + "__toggle-all-button");

        [Test]
        public void AddingWindows_ListsEachTitleOnce_AndStartsWithOnlyMasterVisible()
        {
            var player = Master.AddWindow("Player");
            var items = Master.AddWindow("Items");
            simulate.FrameUpdate();

            Assert.That(rootVisualElement.Query(className: DebugConst.MasterWindowClassName).ToList(), Has.Count.EqualTo(1));
            Assert.That(rootVisualElement.Query<Button>(className: DebugConst.ClassName + "__toggle-all-button").ToList(), Has.Count.EqualTo(1));
            Assert.That(Master.parent.Q<Label>("window-label").text, Is.EqualTo("Debug Toolkit"));
            Assert.That(Master.parent.resolvedStyle.display, Is.EqualTo(DisplayStyle.Flex));
            Assert.That(Master.Query<Toggle>().ToList().Select(toggle => toggle.text), Is.EquivalentTo(new[] { "Player", "Items" }));
            Assert.That(player.ClassListContains(DebugConst.WindowContentClassName), Is.True);
            Assert.That(player.parent.Q<Label>("window-label").text, Is.EqualTo("Player"));
            Assert.That(player.parent.resolvedStyle.display, Is.EqualTo(DisplayStyle.None));
            Assert.That(items.parent.resolvedStyle.display, Is.EqualTo(DisplayStyle.None));
        }

        [Test]
        public void WindowToggleAndCloseButton_KeepVisibilityValueAndColorInSync()
        {
            var window = Master.AddWindow("Player").parent;
            // Keep the list toggle exposed even while the child is in front of it.
            window.style.left = 600;
            var toggle = WindowToggle("Player");
            simulate.FrameUpdate();

            AssertVisibility(false);
            Click(toggle);
            AssertVisibility(true);
            Click(toggle);
            AssertVisibility(false);
            Click(toggle);
            Click(window.Q<Button>(className: DebugConst.ClassName + "__delete-button"));
            AssertVisibility(false);

            void AssertVisibility(bool visible)
            {
                Assert.That(window.resolvedStyle.display, Is.EqualTo(visible ? DisplayStyle.Flex : DisplayStyle.None));
                Assert.That(toggle.value, Is.EqualTo(visible));
                var color = visible ? DebugConst.StyleColor.WindowVisible : DebugConst.StyleColor.WindowHidden;
                Assert.That(toggle.style.backgroundColor.value, Is.EqualTo(color.value));
            }
        }

        [Test]
        public void ToggleAll_HidesWindowsAndReopensTopLevelWindows()
        {
            var child = Master.AddWindow("Player");
            var nested = child.AddWindow("Details");
            Click(WindowToggle("Player"));
            Click(child.Q<Toggle>());
            Assert.That(nested.parent.resolvedStyle.display, Is.EqualTo(DisplayStyle.Flex));

            Click(ToggleAll);
            Assert.That(Master.parent.resolvedStyle.display, Is.EqualTo(DisplayStyle.None));
            Assert.That(child.parent.resolvedStyle.display, Is.EqualTo(DisplayStyle.None));
            Assert.That(nested.parent.resolvedStyle.display, Is.EqualTo(DisplayStyle.None));

            Click(ToggleAll);
            Assert.That(Master.parent.resolvedStyle.display, Is.EqualTo(DisplayStyle.Flex));
            Assert.That(child.parent.resolvedStyle.display, Is.EqualTo(DisplayStyle.Flex));
            Assert.That(WindowToggle("Player").value, Is.True);
            Assert.That(nested.parent.resolvedStyle.display, Is.EqualTo(DisplayStyle.None));
        }

        [Test]
        public void DraggingAnExposedHeader_MovesItsWindowAndBringsItToFront()
        {
            var first = Master.AddWindow("Player").parent;
            var second = Master.AddWindow("Items").parent;
            Click(ToggleAll);
            Click(ToggleAll);
            var container = first.parent;
            Assert.That(container.IndexOf(first), Is.LessThan(container.IndexOf(second)));

            var original = first.worldBound.position;
            var start = first.Q("drag-area").worldBound.center;
            var delta = new Vector2(80, 40);
            simulate.DragAndDrop(start, start + delta);
            simulate.FrameUpdate();

            Assert.That(container.IndexOf(first), Is.GreaterThan(container.IndexOf(second)));
            Assert.That(Vector2.Distance(first.worldBound.position, original + delta), Is.LessThan(1f));
        }
    }
}