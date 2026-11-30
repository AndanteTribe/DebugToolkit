#if UNITY_EDITOR
using System.Collections.Generic;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TextCore.Text;
using UnityEngine.UIElements;

namespace DebugToolkit.Tests
{
    public class ExternalResourcesTest
    {
        [Test]
        public void BuildResourceCopy_CanCustomizePanelAndTextSettingsWithoutChangingSource()
        {
            var source = ScriptableObject.CreateInstance<ExternalResources>();
            var fallback = ScriptableObject.CreateInstance<FontAsset>();
            ExternalResources copy = null;
            PanelTextSettings sourceText = null;
            PanelTextSettings copyText = null;
            try
            {
                sourceText = source.FillPanelTextSettings();
                Assert.That(source.PanelSettings.textSettings, Is.SameAs(sourceText));
                Assert.That(source.FillPanelTextSettings(), Is.SameAs(sourceText));
                source.PanelSettings.scale = 2;
                sourceText.fallbackFontAssets = new List<FontAsset> { fallback };

                copy = source.Clone();
                copyText = copy.FillPanelTextSettings(forceCreate: true);
                Assert.That(copy.PanelSettings.scale, Is.EqualTo(2));
                Assert.That(copy.PanelSettings, Is.Not.SameAs(source.PanelSettings));
                Assert.That(copy.PanelSettings.textSettings, Is.SameAs(copyText));
                Assert.That(copyText, Is.Not.SameAs(sourceText));
                Assert.That(copyText.fallbackFontAssets, Is.EqualTo(new[] { fallback }));

                copy.PanelSettings.scale = 3;
                copyText.fallbackFontAssets.Clear();
                Assert.That(source.PanelSettings.scale, Is.EqualTo(2));
                Assert.That(source.PanelSettings.textSettings, Is.SameAs(sourceText));
                Assert.That(sourceText.fallbackFontAssets, Is.EqualTo(new[] { fallback }));
            }
            finally
            {
                if (copy != null)
                {
                    Object.DestroyImmediate(copy.PanelSettings);
                    Object.DestroyImmediate(copy);
                }
                Object.DestroyImmediate(copyText);
                Object.DestroyImmediate(source.PanelSettings);
                Object.DestroyImmediate(sourceText);
                Object.DestroyImmediate(source);
                Object.DestroyImmediate(fallback);
            }
        }
    }
}
#endif