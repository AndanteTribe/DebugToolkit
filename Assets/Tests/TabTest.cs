using NUnit.Framework;
using UnityEngine.UIElements;

namespace DebugToolkit.Tests
{
    public class TabTest : TestBase
    {
        [Test]
        public void ClickingTabHeaders_SwitchesBetweenTheReturnedScrollViews()
        {
            var window = Master.AddWindow("Player");
            var (tabs, stats) = window.AddTab("Stats");
            var items = tabs.AddTab("Items");
            stats.Add(new Label("Health"));
            items.Add(new Label("Potion"));
            Click(WindowToggle("Player"));

            var first = tabs.GetTab(0);
            var second = tabs.GetTab(1);
            Assert.That(first.label, Is.EqualTo("Stats"));
            Assert.That(second.label, Is.EqualTo("Items"));
            Assert.That(first.Q<ScrollView>(), Is.SameAs(stats));
            Assert.That(second.Q<ScrollView>(), Is.SameAs(items));
            Assert.That(tabs.activeTab, Is.SameAs(first));

            Click(second.tabHeader);
            Assert.That(tabs.activeTab, Is.SameAs(second));
            Assert.That(second.resolvedStyle.display, Is.EqualTo(DisplayStyle.Flex));
            Assert.That(first.resolvedStyle.display, Is.EqualTo(DisplayStyle.None));
            Click(first.tabHeader);
            Assert.That(tabs.activeTab, Is.SameAs(first));
        }
    }
}