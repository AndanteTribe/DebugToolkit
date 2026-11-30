using System;
using System.Globalization;
using System.Linq;
using System.Text.RegularExpressions;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;
using UnityEngine.UIElements;

namespace DebugToolkit.Tests
{
    public class CustomElementTest : TestBase
    {
        [Test]
        public void AddProfileInfoLabel_DisplaysCorrectProfileInfo()
        {
            var window = Master.AddWindow("Profile");
            window.AddProfileInfoLabel();
            Click(WindowToggle("Profile"));
            var label = window.Q<Label>();

            // Inspect one displayed sample; sampling again can return values from a different frame.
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
        public void ConsoleView_SearchAndSeverityFiltersCombine_AndClearRemovesVisibleRows()
        {
            var console = OpenConsole();
            Debug.Log("UITest player joined");
            Debug.LogWarning("UITest player warning");
            LogAssert.Expect(LogType.Error, "UITest player error");
            Debug.LogError("UITest player error");
            Debug.Log("UITest unrelated");

            Click(console.Q<TextField>());
            simulate.TypingText("PLAYER");
            simulate.FrameUpdate();
            AssertMessages("UITest player joined", "UITest player warning", "UITest player error");
            ToggleSeverity("Log");
            AssertMessages("UITest player warning", "UITest player error");
            ToggleSeverity("Warning");
            AssertMessages("UITest player error");
            ToggleSeverity("Error");
            AssertMessages();
            ToggleSeverity("Log");
            AssertMessages("UITest player joined");
            Click(console.Query<Button>().Where(button => button.text == "Clear").First());
            AssertMessages();

            void ToggleSeverity(string label) => Click(console.Query<Toggle>().Where(toggle => toggle.label == label).First());
            void AssertMessages(params string[] expected)
            {
                var messages = console.Q<ListView>().itemsSource.Cast<(string message, string, LogType, DateTime)>()
                    .Select(entry => entry.message);
                Assert.That(messages, Is.EqualTo(expected));
            }
        }

        [Test]
        public void ConsoleView_TimestampAndStackTraceTogglesReformatAnExistingRow()
        {
            var console = OpenConsole();
            const string message = "UITest log formatting";
            var previousTrace = Application.GetStackTraceLogType(LogType.Log);
            try
            {
                Application.SetStackTraceLogType(LogType.Log, StackTraceLogType.ScriptOnly);
                Debug.Log(message);
            }
            finally
            {
                Application.SetStackTraceLogType(LogType.Log, previousTrace);
            }
            simulate.FrameUpdate();

            var list = console.Q<ListView>();
            string RowText() => list.Query<Label>().Where(row => row.text.Contains(message)).First().text;
            var timestamp = console.Query<Toggle>().Where(toggle => toggle.label == "Timestamp").First();
            var stackTrace = console.Query<Toggle>().Where(toggle => toggle.label == "StackTrace").First();

            Assert.That(RowText(), Does.Match(@"^\[Log\] \[\d{2}.\d{2}.\d{2}\.\d{3}\] UITest log formatting$"));
            Click(timestamp);
            Assert.That(RowText(), Is.EqualTo("[Log] " + message));
            Click(stackTrace);
            Assert.That(RowText(), Does.StartWith("[Log] " + message + Environment.NewLine));
            Assert.That(RowText(), Does.Contain(nameof(ConsoleView_TimestampAndStackTraceTogglesReformatAnExistingRow)));
            Click(stackTrace);
            Assert.That(RowText(), Is.EqualTo("[Log] " + message));
        }

        [Test]
        public void ConsoleView_ClickLogEntry_CopiesOnlyItsDisplayedTextAndHighlightsIt()
        {
            var console = OpenConsole();
            Debug.Log("Pressed log message");
            Debug.LogWarning("Other warning message");
            simulate.FrameUpdate();
            var list = console.Q<ListView>();
            var row = list.Query<Label>().Where(label => label.text.Contains("Pressed log message")).First();
            Assert.That(row, Is.Not.Null);
            Assert.That(console.Query<Button>().Where(button => button.text == "Copy").First(), Is.Null);

            var previousClipboard = GUIUtility.systemCopyBuffer;
            try
            {
                GUIUtility.systemCopyBuffer = "";
                // Inspect transient feedback before the next scheduled list update.
                simulate.Click(row);
                Assert.That(GUIUtility.systemCopyBuffer, Is.EqualTo(row.text));
                Assert.That(row.style.borderLeftWidth.value, Is.GreaterThan(0f));
                Assert.That(row.style.unityFontStyleAndWeight.value, Is.EqualTo(FontStyle.Bold));
                simulate.FrameUpdateMs(500);
                Assert.That(row.style.borderLeftWidth.value, Is.Zero);
                Assert.That(row.style.unityFontStyleAndWeight.value, Is.EqualTo(FontStyle.Normal));
            }
            finally
            {
                GUIUtility.systemCopyBuffer = previousClipboard;
            }
        }

        [Test]
        public void HistoryTextField_UndoRedoAndNewInputFollowEditHistory()
        {
            var field = new HistoryTextField();
            var modifier = Application.platform is RuntimePlatform.OSXEditor or RuntimePlatform.OSXPlayer
                ? EventModifiers.Command : EventModifiers.Control;
            Master.Add(field);
            Click(field);
            simulate.TypingText("ab");
            Assert.That(field.value, Is.EqualTo("ab"));

            simulate.KeyPress(KeyCode.Z, modifier);
            simulate.FrameUpdate();
            Assert.That(field.value, Is.EqualTo("a"));
            simulate.KeyPress(KeyCode.Z, modifier | EventModifiers.Shift);
            simulate.FrameUpdate();
            Assert.That(field.value, Is.EqualTo("ab"));
            simulate.KeyPress(KeyCode.Z, modifier);
            simulate.FrameUpdate();
            simulate.TypingText("c");
            simulate.KeyPress(KeyCode.Z, modifier | EventModifiers.Shift);
            Assert.That(field.value, Is.EqualTo("ac"));
        }

        private VisualElement OpenConsole()
        {
            ConsoleView.Initialize();
            var console = Master.AddWindow("Console").AddConsoleView();
            Click(WindowToggle("Console"));
            return console;
        }
    }
}