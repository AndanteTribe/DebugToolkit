using System;
using System.Globalization;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.TestTools;
using UnityEngine.UIElements;

namespace DebugToolkit.Tests
{
    public class CustomElementTest : TestBase
    {
        private DebugViewTestBase _debugViewCustomElementTest;

        [OneTimeSetUp]
        public override void OneTimeSetUp() => base.OneTimeSetUp();

        [SetUp]
        public override async Task SetUp()
        {
            await base.SetUp();
            _debugViewCustomElementTest = new DebugViewTestBase();
            _debugViewCustomElementTest.Start();
        }

        [TearDown]
        public override async Task TearDown()
        {
            await base.TearDown();

            // Destroy the instance. In some cases, it might be better not to do this.
            _debugViewCustomElementTest = null;
        }

        [Test]
        public async Task AddProfileInfoLabel_DisplaysCorrectProfileInfo()
        {
            var root = _debugViewCustomElementTest.Root;
            var window = root.AddWindow("TestWindow");
            window.parent.style.display = DisplayStyle.Flex;
            window.AddProfileInfoLabel();
            var label = window.Q<Label>();

            Assert.That(label, Is.Not.Null, "label should be added");
            await Awaitable.EndOfFrameAsync();

            // Inspect the displayed sample; sampling again can return values from a different frame.
            var separator = Regex.Escape(NumberFormatInfo.CurrentInfo.NumberDecimalSeparator);
            var infinity = Regex.Escape(NumberFormatInfo.CurrentInfo.PositiveInfinitySymbol);
            var timing = $@"(?:\d+|{infinity})fps \( \d+{separator}\dms\)";
            var lines = label.text.TrimEnd().Split(new[] { Environment.NewLine }, StringSplitOptions.None);
            Assert.That(lines, Has.Length.EqualTo(6));
            Assert.That(lines[0], Is.EqualTo("<b>Performance</b>"));
            Assert.That(lines[1], Does.Match(@"^Frame: \d+$"));
            Assert.That(lines[2], Does.Match(@"^GC: \d+$"));
            Assert.That(lines[3], Does.Match($"^CPU: {timing}$"));
            Assert.That(lines[4], Does.Match($"^GPU: {timing}$"));
            Assert.That(lines[5], Does.Match($@"^Memory: \d+{separator}\d{{2}}GB$"));
        }

        [Test]
        [TestCase(220, 332, 441, LogType.Error)]
        [TestCase(220, 441, 332, LogType.Warning)]
        [TestCase(332, 441, 220, LogType.Log)]
        [TestCase(332, 220, 441, LogType.Error)]
        [TestCase(441, 220, 332, LogType.Warning)]
        [TestCase(441, 332, 220, LogType.Log)]
        public async Task ConsoleView_SearchAndCategorizeMessages_WorksCorrectly(
            int positionX0, int positionX1, int positionX2, LogType type)
        {
            ConsoleView.Initialize();

            var window = _debugViewCustomElementTest.Root.AddWindow("TestWindow");
            window.parent.style.display = DisplayStyle.Flex;
            var consoleView = window.AddConsoleView();
            Assert.That(consoleView, Is.Not.Null, "ConsoleView has not been created.");

            Debug.Log("Test log message");
            Debug.LogWarning("Test warning message");
            LogAssert.Expect("Test error message");
            Debug.LogError("Test error message");

            await Awaitable.NextFrameAsync();

            var listView = consoleView.Q<ListView>();
            Assert.That(listView, Is.Not.Null, "The ListView does not exist.");
            var items = listView.itemsSource;
            Assert.That(items, Is.Not.Null, "The list items are not created.");
            Assert.That(items.Count, Is.GreaterThanOrEqualTo(3), "There are fewer than 3 items in the ListView.");

            var mouse = InputSystem.AddDevice<Mouse>();
            await ClickAtPositionAsync(mouse, new Vector2(positionX0, 852));

            var filteredItems = listView.itemsSource;
            Assert.That(filteredItems, Is.Not.Null, "1: The type of the filter result is incorrect.");
            Assert.That(filteredItems.Count, Is.EqualTo(2), "1: The search results are not filtered correctly.");

            await ClickAtPositionAsync(mouse, new Vector2(positionX1, 852));

            filteredItems = listView.itemsSource;
            Assert.That(filteredItems, Is.Not.Null, "2: The type of the filter result is incorrect.");
            Assert.That(filteredItems.Count, Is.EqualTo(1), "2: The search results are not filtered correctly.");
            var logEntry = filteredItems[0] as (string, string, LogType, DateTime)?;
            Assert.That(logEntry?.Item3, Is.EqualTo(type), "2: The log type of the filter result is not a warning.");

            await ClickAtPositionAsync(mouse, new Vector2(positionX2, 852));

            filteredItems = listView.itemsSource;
            Assert.That(filteredItems, Is.Not.Null, "3: The type of the filter result is incorrect.");
            Assert.That(filteredItems.Count, Is.EqualTo(0), "3: The search results are not filtered correctly.");
        }

        [Test]
        public async Task ConsoleView_ClickLogEntry_CopiesPressedLogText()
        {
            ConsoleView.Initialize();
            GUIUtility.systemCopyBuffer = "";

            var window = _debugViewCustomElementTest.Root.AddWindow("TestWindow");
            window.parent.style.display = DisplayStyle.Flex;
            var consoleView = window.AddConsoleView();

            Debug.Log("Pressed log message");
            Debug.LogWarning("Other warning message");

            await Awaitable.NextFrameAsync();

            var listView = consoleView.Q<ListView>();
            Assert.That(listView, Is.Not.Null, "The ListView does not exist.");
            Assert.That(listView.itemsSource.Count, Is.GreaterThanOrEqualTo(2), "The ListView should contain test logs.");

            var buttons = consoleView.Query<Button>().ToList();
            Assert.That(buttons.Exists(button => button.text == "Copy"), Is.False, "Bulk copy button should not exist.");

            var labels = consoleView.Query<Label>().ToList();
            var logLabel = labels.Find(label => label.text.Contains("Pressed log message"));
            Assert.That(logLabel, Is.Not.Null, "The log entry label should exist.");

            using var clickEvent = ClickEvent.GetPooled();
            clickEvent.target = logLabel;
            logLabel.SendEvent(clickEvent);

            Assert.That(GUIUtility.systemCopyBuffer, Does.Contain("Pressed log message"));
            Assert.That(GUIUtility.systemCopyBuffer, Does.Not.Contain("Other warning message"));
            Assert.That(logLabel.style.borderLeftWidth.value, Is.GreaterThan(0f));
            Assert.That(logLabel.style.unityFontStyleAndWeight.value, Is.EqualTo(FontStyle.Bold));
        }
    }
}