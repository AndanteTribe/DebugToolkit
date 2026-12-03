using NUnit.Framework;
using UnityEngine;
using UnityEngine.UIElements;
using UnityEngine.UIElements.TestFramework;

namespace DebugToolkit.Tests
{
    public abstract class TestBase : RuntimeUITestFixture
    {
        private UIDocument _document;
        private PanelSettings _settings;
        protected VisualElement Master { get; private set; }

        public override void FixtureOneTimeSetUp()
        {
            _settings = Object.Instantiate(ExternalResources.LoadPanelSettings());
            _document = new GameObject("DebugToolkit test UI").AddComponent<UIDocument>();
            _document.panelSettings = _settings;
            SetUIContent(_document);
            clearContentAfterTest = true;
            base.FixtureOneTimeSetUp();
        }

        public override void FixtureOneTimeTearDown()
        {
            base.FixtureOneTimeTearDown();
            Object.DestroyImmediate(_document.gameObject);
            Object.DestroyImmediate(_settings);
        }

        [SetUp]
        public void CreateViewer()
        {
            Master = DebugViewer.Create(_document);
            simulate.FrameUpdate();
        }

        protected Toggle WindowToggle(string title) =>
            Master.Query<Toggle>(className: DebugConst.ToggleWindowDisplayClassName)
                .Where(toggle => toggle.text == title).First();

        protected void Click(VisualElement element)
        {
            Assert.That(element, Is.Not.Null);
            simulate.FrameUpdate();
            simulate.Click(element);
            simulate.FrameUpdate();
        }
    }
}