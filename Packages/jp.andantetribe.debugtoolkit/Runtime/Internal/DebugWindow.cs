#nullable enable

using UnityEngine.UIElements;

namespace DebugToolkit
{
    /// <summary>
    ///  <see cref="VisualElement"/> for debug window
    /// </summary>
    internal sealed class DebugWindow : VisualElement
    {
        /// <summary>
        /// Indicates whether this debug window was the most recently interacted with window.
        /// Used to determine focus and input priority among multiple debug windows.
        /// </summary>
        public bool IsLastOperated { get; set; } = false;

        /// <summary>
        /// Reference to the toggle button that controls this window's visibility state.
        /// This toggle is typically located in the parent window's UI.
        /// Note: The master window does not utilize this toggle button.
        /// </summary>
        public Toggle? VisibilityToggleButton { get; set; }

        public bool IsVisible => style.display == DisplayStyle.Flex;

        public bool ShouldBeVisibleByDefault =>
            IsLastOperated ||
            ClassListContains(DebugConst.MasterWindowClassName) ||
            this.GetDebugWindowParent().ClassListContains(DebugConst.MasterWindowClassName);

        public void SetVisible(bool value)
        {
            if (VisibilityToggleButton != null)
            {
                VisibilityToggleButton.value = value;
            }
            style.display = value ? DisplayStyle.Flex : DisplayStyle.None;
        }
    }
}