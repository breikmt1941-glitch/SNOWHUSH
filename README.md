# SNOWHUSH

A lightweight Windows 11 desktop snow overlay.

## Build

GitHub Actions builds a self-contained Windows x64 ZIP when changes are pushed to `main`. Open **Actions**, select the latest successful **Build SNOWHUSH** run, and download the `SNOWHUSH-win-x64` artifact.

## First milestone

- Transparent, click-through desktop overlay
- Animated snowfall and cursor interaction
- System-tray menu and basic settings
- Optional Windows startup integration

Snow accumulation on individual window edges, taskbar elements, and icons is planned for a later milestone and is not included yet.

## Development

Requires Windows 10/11 and the .NET 8 SDK. The published ZIP is self-contained and does not require the .NET runtime.