using System.Collections.Generic;
using System.IO;
using System.Threading.Tasks;
using NUnit.Framework;
#if UNITY_EDITOR
using UnityEditor;
#endif
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UIElements;

namespace DebugToolkit.Tests
{
    public class UssTest : TestBase
    {
#if UNITY_EDITOR
        private EditorWindow _gameView;
        private Rect _position;
        private Vector2 _minSize, _maxSize;

        public override void FixtureOneTimeSetUp()
        {
            base.FixtureOneTimeSetUp();
            // Match the Game View used for the existing screenshot series.
            _gameView = EditorWindow.GetWindow(System.Type.GetType("UnityEditor.GameView,UnityEditor"));
            _position = _gameView.position;
            _minSize = _gameView.minSize;
            _maxSize = _gameView.maxSize;
            _gameView.minSize = _gameView.maxSize = new Vector2(1920, 1080);
            _gameView.position = new Rect(0, 0, 1920, 1080);
        }

        public override void FixtureOneTimeTearDown()
        {
            _gameView.minSize = _minSize;
            _gameView.maxSize = _maxSize;
            _gameView.position = _position;
            base.FixtureOneTimeTearDown();
        }
#endif

        [TestCase(false, "UssWindow_AllElementsTest")]
        [TestCase(true, "UssTab_AllElementsTest")]
        public async Task StyledControls_ScrollFromTopToBottom(bool inTab, string screenshotPrefix)
        {
            var loadScene = !SceneManager.GetSceneByName("DefaultTests").isLoaded;
            if (loadScene)
            {
                await SceneManager.LoadSceneAsync("DefaultTests", LoadSceneMode.Additive);
            }
            try
            {
                var title = inTab ? "UssTabTest" : "UssWindowTest";
                var window = Master.AddWindow(title);
                ScrollView scroll;
                if (inTab)
                {
                    (_, scroll) = window.AddTab("Test");
                }
                else
                {
                    scroll = new ScrollView();
                    window.Add(scroll);
                }
                AddAllUIElements(scroll);
                Click(WindowToggle(title));
                Assert.That(window.parent.resolvedStyle.display, Is.EqualTo(DisplayStyle.Flex));
                Assert.That(scroll.scrollOffset.y, Is.Zero);
                Assert.That(scroll.verticalScroller.highValue, Is.GreaterThan(0));
                await CaptureScreenAsync(screenshotPrefix + "_scroll-before");

                // A positive wheel delta scrolls towards the end of a UI Toolkit ScrollView.
                simulate.ScrollWheel(scroll.contentViewport, new Vector2(0, 100));
                simulate.FrameUpdate();
                Assert.That(scroll.scrollOffset.y, Is.EqualTo(scroll.verticalScroller.highValue).Within(1f));
                await CaptureScreenAsync(screenshotPrefix + "_scroll-after");
            }
            finally
            {
                if (loadScene)
                {
                    await SceneManager.UnloadSceneAsync("DefaultTests");
                }
            }
        }

        private static async Awaitable CaptureScreenAsync(string name)
        {
            await Awaitable.NextFrameAsync();
            await Awaitable.EndOfFrameAsync();
            var directory = Path.Combine(Application.dataPath, "..", "artifacts-screenshot", "current");
            Directory.CreateDirectory(directory);
            var texture = ScreenCapture.CaptureScreenshotAsTexture();
            try
            {
                File.WriteAllBytes(Path.Combine(directory, name + ".png"), texture.EncodeToPNG());
            }
            finally
            {
                Object.DestroyImmediate(texture);
            }
        }

        private enum TestEnum
        {
            ValueA,
            ValueB,
            ValueC
        }

        private static void AddAllUIElements(VisualElement container)
        {
            // Label
            var label = new Label { text = "Test Label" };
            container.Add(label);

            // Button
            var button = new Button { text = "Test Button" };
            button.clicked += () => Debug.Log("Button Clicked");
            container.Add(button);

            // Toggle
            var toggle = new Toggle { label = "Test Toggle" };
            toggle.RegisterValueChangedCallback(evt => Debug.Log($"Toggle Value Changed: {evt.newValue}"));
            container.Add(toggle);

            // Toggle Button Group
            var toggleGroup = new ToggleButtonGroup() { label = "Test Toggle Button Group" };
            var toggle1 = new Toggle { label = "Test Toggle 1" };
            toggle1.RegisterValueChangedCallback(evt => Debug.Log($"Toggle 1 Value Changed: {evt.newValue}"));
            toggleGroup.Add(toggle1);
            var toggle2 = new Toggle { label = "Test Toggle 2" };
            toggle2.RegisterValueChangedCallback(evt => Debug.Log($"Toggle 2 Value Changed: {evt.newValue}"));
            toggleGroup.Add(toggle2);
            var toggle3 = new Toggle { label = "Test Toggle 3" };
            toggle3.RegisterValueChangedCallback(evt => Debug.Log($"Toggle 3 Value Changed: {evt.newValue}"));
            toggleGroup.Add(toggle3);
            container.Add(toggleGroup);

            // TextField
            var textField = new TextField { label = "Test TextField" };
            textField.RegisterValueChangedCallback(evt => Debug.Log($"TextField Value Changed: {evt.newValue}"));
            container.Add(textField);

            // Foldout
            var foldout = new Foldout { text = "Test Foldout" };
            var foldoutContent = new Label("Foldout Content");
            foldout.Add(foldoutContent);
            container.Add(foldout);

            // Slider
            var slider = new Slider(0, 100) { label = "Test Slider", showInputField = true };
            slider.RegisterValueChangedCallback(evt => Debug.Log($"Slider Value Changed: {evt.newValue}"));
            container.Add(slider);

            // SliderInt
            var sliderInt = new SliderInt(0, 100) { label = "Test SliderInt", showInputField = true };
            sliderInt.RegisterValueChangedCallback(evt => Debug.Log($"SliderInt Value Changed: {evt.newValue}"));
            container.Add(sliderInt);

            // MinMaxSlider
            var minMaxSlider = new MinMaxSlider("Test MinMaxSlider", 0, 100, 25, 75);
            minMaxSlider.RegisterValueChangedCallback(evt => Debug.Log($"MinMaxSlider Value Changed: {evt.newValue}"));
            container.Add(minMaxSlider);

            // ProgressBar
            var progressBar = new ProgressBar { title = "Test ProgressBar", lowValue = 0, highValue = 100, value = 50 };
            container.Add(progressBar);

            // Dropdown
            var choices = new List<string> { "Choice 1", "Choice 2", "Choice 3" };
            var dropdown = new DropdownField("Test Dropdown", choices, 0);
            dropdown.RegisterValueChangedCallback(evt => Debug.Log($"Dropdown Value Changed: {evt.newValue}"));
            container.Add(dropdown);

            // EnumField
            var enumField = new EnumField("Test EnumField", TestEnum.ValueA);
            enumField.RegisterValueChangedCallback(evt => Debug.Log($"EnumField Value Changed: {evt.newValue}"));
            container.Add(enumField);

            // RadioButton
            var radioButton = new RadioButton { label = "Test RadioButton" };
            radioButton.RegisterValueChangedCallback(evt => Debug.Log($"RadioButton Value Changed: {evt.newValue}"));
            container.Add(radioButton);

            // RadioButtonGroup
            var radioButtonGroup = new RadioButtonGroup("Test RadioButtonGroup");
            var rb1 = new RadioButton("RB Option 1");
            var rb2 = new RadioButton("RB Option 2");
            var rb3 = new RadioButton("RB Option 3");
            radioButtonGroup.Add(rb1);
            radioButtonGroup.Add(rb2);
            radioButtonGroup.Add(rb3);
            container.Add(radioButtonGroup);
        }
    }
}