[![Run the Unity Test](https://github.com/AndanteTribe/DebugToolkit/actions/workflows/unity-test.yml/badge.svg)](https://github.com/AndanteTribe/DebugToolkit/actions/workflows/unity-test.yml)
[![Readme_JP](https://img.shields.io/badge/DebugToolkit-Japanese-red)](README_JP.md)
[![OpenUPM](https://img.shields.io/npm/v/jp.andantetribe.debugtoolkit?label=openupm\&registry_uri=https://package.openupm.com)](https://openupm.com/packages/jp.andantetribe.debugtoolkit/)
# DebugToolkit

DebugToolkit is a library that makes it easy to build runtime debug menus.

![img.png](Documentation/debugtoolkit.png)

## Overview

DebugToolkit helps you quickly create runtime debug UIs using Unity UIToolkit without writing USS styles. You can build and operate everything with C# scripts only. It provides useful features for development and debugging such as creating draggable debug windows, showing performance information, viewing console logs, and a text field with undo/redo history.

### Concept
DebugToolkit is designed based on the following concepts:

1. Add debug features using C# code only
2. Engineers don’t need to worry about layout and styling
3. Minimal and low dependency

## Quick Start

### Install

Download a Unity package from [Releases](https://github.com/AndanteTribe/DebugToolkit/releases), or add via Package Manager using the following URL:

```
https://github.com/AndanteTribe/DebugToolkit.git?path=Packages/jp.andantetribe.debugtoolkit
```

### Setup

DebugToolkit is enabled by default after installation. No additional setup is required.

**Optional:** If you want to disable DebugToolkit entirely, add `DISABLE_DEBUGTOOLKIT` to Project Settings > Player > Other Settings > Script Compilation > Scripting Define Symbols.

### Basic Usage

Call `DebugViewer.Create()` at runtime. It returns the master window's content as a `VisualElement`. Add controls to it directly, or use `AddWindow()` to create another window.

| Call | Where the menu is created |
| --- | --- |
| `DebugViewer.Create()` | In a new `UIDocument` that persists across scene changes. Each call creates a new menu. |
| `DebugViewer.Create(panelSettings, themeStyleSheet)` | In a new persistent document with optional `PanelSettings` and `ThemeStyleSheet`. The theme is assigned only if the settings have none; an existing theme takes precedence. |
| `DebugViewer.Create(document)` | In an existing `UIDocument`, alongside its current UI. Its lifetime and existing panel settings are preserved. If no settings are assigned, the toolkit assigns its defaults. The document must be active and attached to a panel when the menu is built. |

### Example

```csharp
#if !DISABLE_DEBUGTOOLKIT
using DebugToolkit;
using UnityEngine;
using UnityEngine.UIElements;

public class DebugInitializer : MonoBehaviour
{
    void Start()
    {
        var root = DebugViewer.Create();

        // Add performance info label
        root.AddProfileInfoLabel();

        // Add a button
        var button = new Button() { text = "Hoge" };
        button.RegisterCallback<ClickEvent>(_ => Debug.Log("Hoge"));
        root.Add(button);
    }
}
#endif
```

![quick-start-example1.png](Documentation/quick-start-example1.png)
![quick-start-example2.png](Documentation/quick-start-example2.png)

### Toggle All Visibility
While using DebugToolkit, a toggle button is shown at the bottom of the screen. Pressing it toggles visibility of all debug windows. You can also restore windows that you’ve hidden.

## Samples

You can import `Samples` from Package Manager to try sample scenes and scripts.

## Extension Methods

### `VisualElement AddWindow(this VisualElement root, string windowName = "")`
Adds a new debug window.
```csharp
#if !DISABLE_DEBUGTOOLKIT
var root = DebugViewer.Create();
var window = root.AddWindow("Window1");
window.Add(new Label("This is New Window"));
#endif
```
![window.png](Documentation/window.png)
![window-open.png](Documentation/window-open.png)

### `VisualElement AddConsoleView(this VisualElement root)`
Adds a console log viewer. You can check Unity’s console logs at runtime.
```csharp
#if !DISABLE_DEBUGTOOLKIT
var root = DebugViewer.Create();
root.AddConsoleView();
#endif
```
![console.png](Documentation/console.png)

### `void AddProfileInfoLabel(this VisualElement visualElement)`
Adds a label that shows performance information.
The default update interval is 500 ms. To change it, pass a `TimeSpan`, e.g. `root.AddProfileInfoLabel(System.TimeSpan.FromSeconds(1));`.
```csharp
#if !DISABLE_DEBUGTOOLKIT
var root = DebugViewer.Create();
root.AddProfileInfoLabel();
#endif
```
![profile-info-label.png](Documentation/profile-info-label.png)

### `ScrollView AddTab(this TabView tabView, string label = "")`
Adds a new tab to an existing TabView.

### `(TabView, ScrollView) AddTab(this VisualElement root, string label = "")`
Adds a TabView and a tab to the target VisualElement.

```csharp
#if !DISABLE_DEBUGTOOLKIT
var root = DebugViewer.Create();
var (tabView, scrollView) = root.AddTab("Tab1");
tabView.AddTab("Tab2");
scrollView.Add(new Button(() => { Debug.Log("Button Clicked!"); }) { text = "Click Me" });
#endif
```
![tab.png](Documentation/tab.png)

## Custom UI Elements

### `HistoryTextField`
A TextField with undo/redo history.
- Undo: `Ctrl or Cmd + Z`
- Redo: `Ctrl or Cmd + Y` or `Ctrl or Cmd + Shift + Z`
```csharp
#if !DISABLE_DEBUGTOOLKIT
var root = DebugViewer.Create();
var historyTextField = new HistoryTextField("Input");
historyTextField.RegisterValueChangedCallback(evt => Debug.Log(evt.newValue));
root.Add(historyTextField);
#endif
```

## Theming

The look of DebugToolkit is defined by the USS under `ExternalResources/`. The base colors are
low-saturation (close to neutral gray) and the surfaces are translucent, so the menu stays readable
over any game background while still letting you see the game underneath.

### Layout

The sheets are split by responsibility and pulled together by `DebugToolkitUss.uss` with `@import`.
The import order matters: rules of equal specificity are resolved last-one-wins.

| File | Contents |
| --- | --- |
| `Parts/Variables.uss` | Color and metric tokens. Every other sheet reads these and nothing else |
| `Parts/Base.uss` | The window shell, Label, BaseField — the foundation |
| `Parts/Buttons.uss` | Button / ButtonGroup / ToggleButtonGroup |
| `Parts/Fields.uss` | TextField / Toggle / RadioButton / Popup / Enum / Dropdown / Vector fields / Bounds |
| `Parts/Sliders.uss` | Slider / MinMaxSlider / Scroller / ScrollView / ProgressBar |
| `Parts/Containers.uss` | Foldout / Box / HelpBox / GroupBox / TabView / TwoPaneSplitView |
| `Parts/Collections.uss` | ListView / TreeView / MultiColumnListView |
| `Parts/Window.uss` | Debug windows, headers, console — the DebugToolkit-specific elements |

### State conventions

Every interactive element shows its state the same way, through the same tokens.

| State | How it is shown |
| --- | --- |
| `:hover` | One step lighter (`*-hover`) |
| `:active` | One step darker (`*-active`) |
| `:focus` | Border color becomes `--debug-toolkit-color-focus`; the border width never changes, so nothing shifts |
| `:checked` | `--debug-toolkit-color-selected` (success / danger for the on/off of a Toggle) |
| `:disabled` | `*-disabled` plus `--debug-toolkit-color-text-disabled` |

### Recoloring

Override the custom properties on `:root` from your own style sheet — no need to fork the package.

```css
:root {
    /* Let more of the game through. */
    --debug-toolkit-color-surface: rgba(20, 22, 25, 0.5);
    /* Match your project's accent. */
    --debug-toolkit-color-accent: rgb(200, 140, 60);
}
```

The main tokens are below; see `Parts/Variables.uss` for the full set.

| Token | Used for |
| --- | --- |
| `--debug-toolkit-neutral-00`–`-10` | The low-saturation base ramp, darkest to lightest |
| `--debug-toolkit-color-surface` | The window itself (translucent) |
| `--debug-toolkit-color-surface-raised` / `-sunken` | Sections / inputs and grooves |
| `--debug-toolkit-color-surface-overlay` | Surfaces that must stay opaque, such as dropdowns |
| `--debug-toolkit-color-control` / `-hover` / `-active` / `-disabled` | Interactive controls |
| `--debug-toolkit-color-accent` / `-hover` / `-active` / `-disabled` | Draggers, progress fills |
| `--debug-toolkit-color-selected` / `-hover` | Selection |
| `--debug-toolkit-color-focus` | Focus border |
| `--debug-toolkit-color-success` / `-danger` / `-warning` | On/off and log severity |
| `--debug-toolkit-color-text` / `-dim` / `-disabled` | Text |

The few colors that depend on runtime state and therefore come from C# (log row backgrounds, the
window-list toggles) live in `DebugConst.StyleColor`. They mirror the USS tokens: change one and the
other has to follow.

## VR (World Space UI)

For scene placement and XR input, see the UI Toolkit station in the `DemoScene` from Unity’s XR Interaction Toolkit [World Space UI sample](https://docs.unity3d.com/Packages/com.unity.xr.interaction.toolkit@3.3/manual/samples-world-space-ui.html). Configure your world-space `UIDocument` in the scene, then pass it to `DebugViewer.Create(document)` to add the menu. Your project controls its placement and input.

## Requirements

- Unity 6.3 LTS (6000.3) or newer
- UIElements (UIToolkit)

## License

This library is under the MIT License.
