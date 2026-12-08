# MaxContentView

This is a fork and updated port of [Hide Main Menu, Title Bar, and Tabs](https://marketplace.visualstudio.com/items?itemName=Poma.MinimalisticView) extension for Visual Studio 2022/2026.

> This extension hides Menu bar, Title bar, and Tab Well. Menu and title bar are in auto-hide mode and are accessible if you press "Alt" hotkey or hover mouse over window top. Tabs can also be hidden and you can easily switch between them using Ctrl-Tab and other navigation hotkeys.
>
> You can configure setting in Options -> Environment -> MaxContentView.
>
> An extension for programmers who don't use mouse when writing code and want to get rid of unneeded panels that are taking up space and distracting from code.

Because of VS Marketplace Support Team's request, I've changed this extension's name to MaxContentView.

This project is maintained in the repository: [ChrisTorng/MaxContentView](https://github.com/ChrisTorng/MaxContentView)

It is a fork of the original project: [poma/MinimalisticView](https://github.com/poma/MinimalisticView)

In addition to the name and description changes, the following updates have been made:

- The original extension supported Visual Studio 2017/2019 and is no longer maintained.
	- This repository was archived by the owner on Sep 22, 2022. It is now read-only.
	- [#18 Visual Studio 2022 Support](https://github.com/poma/MinimalisticView/issues/18) never resolved.

  This extension drops support for Visual Studio 2017/2019 and instead targets Visual Studio 2022/2026.

- Removed the "Ctrl+Q" hotkey, as it is now used by Visual Studio's "Feature Search" by default.

## Download

You can download the extension from the Visual Studio Marketplace:
[MaxContentView](https://marketplace.visualstudio.com/items?itemName=ChrisTorng.MinimalisticView)

## Vertical document tab auto-hide

In **Options -> Environment -> MaxContentView**, enable **Auto-hide vertical document tabs** after setting Visual Studio's document tab placement to Left or Right.

- Hover within 12 device-independent pixels of the document container's left edge for left tabs, or right edge for right tabs, at any height. Tabs appear after **Tabs mouse enter delay** (default: 300 ms).
- Tabs hide after **Tabs mouse leave delay** (default: 500 ms) once the pointer leaves. They stay open while you interact with their keyboard focus, context menu, or drag operation. Delays are measured in milliseconds and checked every 50 ms.
- The collapsed tab strip reserves 2 device-independent pixels. The native tab layout, theme, and tab commands are retained; Ctrl-Tab still works while tabs are hidden.
- This opt-in mode takes precedence over **Hide tabs**, which otherwise retains its original permanent-hide behavior. Top/bottom tabs are left visible in auto-hide mode.
- Applies to native document containers in the main window, including their split document groups. The edge is relative to the document container, not the physical monitor. Floating document windows and tool-window tabs are not affected. If a native template cannot be recognized, the container is left unchanged and a diagnostic is written to Trace.
- Disable the option to restore the tab strip. Menu/title-bar behavior and its delay settings are independent.

Build the solution with Visual Studio MSBuild after restoring its existing NuGet packages. Use the Visual Studio Developer Command Prompt so `DevEnvDir` is set, or supply your IDE directory through the `DevEnvDir` MSBuild property. The generated VSIX is in `MaxContentView\bin\Debug\MaxContentView.vsix`. This local build is version 4.0.3 and retains the extension identity to upgrade version 4.0.2. Installing an updated VSIX requires restarting Visual Studio.

## Original Extension

The original extension was created by [Poma](https://github.com/poma) and can be found at:

- Marketplace: [Hide Main Menu, Title Bar, and Tabs](https://marketplace.visualstudio.com/items?itemName=Poma.MinimalisticView)
- GitHub: [poma/MinimalisticView](https://github.com/poma/MinimalisticView)