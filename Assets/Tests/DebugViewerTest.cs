using System.Linq;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.UIElements;

namespace DebugToolkit.Tests
{
    public class DebugViewerTest
    {
        [Test]
        public void Create_RejectsNullDocument()
        {
            Assert.Throws<System.ArgumentNullException>(() => DebugViewer.Create((UIDocument)null));
        }

        [Test]
        public void Create_RejectsDocumentDetachedFromPanel()
        {
            var host = new GameObject("Inactive UI");
            try
            {
                host.SetActive(false);
                var document = host.AddComponent<UIDocument>();
                document.panelSettings = ExternalResources.LoadPanelSettings();
                Assert.Throws<System.InvalidOperationException>(() => DebugViewer.Create(document));
            }
            finally
            {
                Object.DestroyImmediate(host);
            }
        }

        [TestCase(true)]
        [TestCase(false)]
        public void Create_FillsMissingThemeOnSuppliedPanelSettings(bool supplyTheme)
        {
            var settings = Object.Instantiate(ExternalResources.LoadPanelSettings());
            var defaultTheme = ExternalResources.LoadThemeStyleSheet();
            var suppliedTheme = supplyTheme ? Object.Instantiate(defaultTheme) : null;
            UIDocument document = null;
            settings.themeStyleSheet = null;
            try
            {
                var master = DebugViewer.Create(settings, suppliedTheme);
                var root = master.GetSafeAreaContainer().parent;
                document = Object.FindObjectsByType<UIDocument>(FindObjectsSortMode.None)
                    .Single(doc => doc.rootVisualElement == root);
                Assert.That(document.panelSettings, Is.SameAs(settings));
                Assert.That(settings.themeStyleSheet, Is.SameAs(supplyTheme ? suppliedTheme : defaultTheme));
            }
            finally
            {
                if (document != null)
                {
                    Object.DestroyImmediate(document.gameObject);
                }
                Object.DestroyImmediate(suppliedTheme);
                Object.DestroyImmediate(settings);
            }
        }

        [Test]
        public void Create_ReturnsMasterContentInAPersistentDocument()
        {
            var master = DebugViewer.Create();
            var container = master.GetSafeAreaContainer();
            var document = Object.FindObjectsByType<UIDocument>(FindObjectsSortMode.None)
                .Single(doc => doc.rootVisualElement == container.parent);
            try
            {
                Assert.That(master, Is.TypeOf<VisualElement>());
                Assert.That(master.ClassListContains(DebugConst.WindowContentClassName), Is.True);
                Assert.That(document.gameObject.scene.name, Is.EqualTo("DontDestroyOnLoad"));
            }
            finally
            {
                Object.DestroyImmediate(document.gameObject);
            }
        }

        [Test]
        public void Create_UsesExistingDocumentAndPreservesItsContentSettingsAndScene()
        {
            var host = new GameObject("Scene UI");
            var scene = host.scene;
            try
            {
                var document = host.AddComponent<UIDocument>();
                var settings = ExternalResources.LoadPanelSettings();
                document.panelSettings = settings;
                var existing = new Label("Scene content");
                document.rootVisualElement.Add(existing);

                var master = DebugViewer.Create(document);
                Assert.That(master.GetSafeAreaContainer().parent, Is.SameAs(document.rootVisualElement));
                Assert.That(existing.parent, Is.SameAs(document.rootVisualElement));
                Assert.That(document.panelSettings, Is.SameAs(settings));
                Assert.That(host.scene, Is.EqualTo(scene));
                Assert.That(master.AddWindow("Player").parent.name, Is.EqualTo("Player"));
            }
            finally
            {
                Object.DestroyImmediate(host);
            }
        }

        [Test]
        public void Create_AssignsDefaultSettingsToAnUnconfiguredDocument()
        {
            var host = new GameObject("Scene UI");
            try
            {
                var document = host.AddComponent<UIDocument>();
                document.panelSettings = null;
                var master = DebugViewer.Create(document);

                Assert.That(document.panelSettings, Is.SameAs(ExternalResources.LoadPanelSettings()));
                Assert.That(master.panel, Is.Not.Null);
                Assert.That(master.GetSafeAreaContainer().parent, Is.SameAs(document.rootVisualElement));
            }
            finally
            {
                Object.DestroyImmediate(host);
            }
        }
    }
}