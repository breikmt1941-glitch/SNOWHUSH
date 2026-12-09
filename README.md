# SNOWHUSH

A self-contained Windows 11 desktop snowfall overlay.

## Included

- Transparent, click-through snowfall overlay across the virtual desktop.
- System-tray icon with Settings, Clear Snow, and Exit commands.
- Live controls for flake density, falling speed, opacity, and size.
- Optional cursor interaction that gently pushes flakes away.
- Settings saved in the current Windows user profile.
- Startup and crash diagnostics written to `%LOCALAPPDATA%\SNOWHUSH\startup.log`.

## Build

Pushes to `main` trigger the **Build SNOWHUSH** GitHub Actions workflow. The workflow publishes a self-contained Windows x64 executable, verifies that the EXE exists, packages it, extracts the ZIP again, and verifies the EXE is present in the archive.

The published ZIP does not require Python or a separately installed .NET runtime.

## Current limitations

Snow is animated over the desktop and reacts to the cursor. Realistic accumulation on individual window frames, taskbar surfaces, and desktop icons is not implemented in this build. Windows startup registration is also not enabled yet.
