#nullable enable

using System;
using UnityEngine;
using UnityEngine.UIElements;
using Object = UnityEngine.Object;

namespace DebugToolkit
{
    public static class DebugViewer
    {
        /// <summary>
        /// Creates a persistent debug menu and returns the content of its master window.
        /// </summary>
        public static VisualElement Create(PanelSettings? panelSettings = null, ThemeStyleSheet? themeStyleSheet = null)
        {
            var obj = new GameObject(nameof(DebugToolkit));
            Object.DontDestroyOnLoad(obj);
            var document = obj.AddComponent<UIDocument>();
            document.panelSettings = ResolvePanelSettings(panelSettings, themeStyleSheet);
            return CreateCore(document);
        }

        /// <summary>
        /// Adds a debug menu to the supplied document, using the toolkit's panel settings if none are assigned.
        /// </summary>
        public static VisualElement Create(UIDocument document)
        {
            if (document == null)
            {
                throw new ArgumentNullException(nameof(document));
            }
            if (document.panelSettings == null)
            {
                document.panelSettings = ResolvePanelSettings(null, null);
            }
            return CreateCore(document);
        }

        private static VisualElement CreateCore(UIDocument document)
        {
            var root = document.rootVisualElement;
            if (root?.panel == null)
            {
                throw new InvalidOperationException("The UIDocument must be attached to a panel before creating a debug menu.");
            }

            var container = new SafeAreaContainer { pickingMode = PickingMode.Ignore };
            container.AddToClassList(DebugConst.SafeAreaContainerClassName);
            root.Add(container);
            var master = container.AddWindow("Debug Toolkit");

            const string toggleClass = DebugConst.ClassName + "__toggle-all-button";
            if (root.Q<Button>(className: toggleClass) == null)
            {
                var button = new Button();
                button.RegisterCallback<ClickEvent, VisualElement>(static (_, master) =>
                {
                    var hideAll = master.GetAllDebugWindows().Where(static window => window.IsVisible).First() != null;
                    foreach (var window in master.GetAllDebugWindows().Build())
                    {
                        if (hideAll || window.ShouldBeVisibleByDefault)
                        {
                            window.SetVisible(!hideAll);
                        }
                    }
                }, master);
                button.AddToClassList(toggleClass);
                container.Add(button);
            }
            return master;
        }

        private static PanelSettings ResolvePanelSettings(PanelSettings? settings, ThemeStyleSheet? theme)
        {
            if (settings == null)
            {
                settings = ExternalResources.LoadPanelSettings();
            }
            if (settings.themeStyleSheet == null)
            {
                settings.themeStyleSheet = theme != null ? theme : ExternalResources.LoadThemeStyleSheet();
            }
            return settings;
        }
    }
}