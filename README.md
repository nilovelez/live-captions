# Live Captions

Minimal WPF desktop app for **live subtitles** using the native Windows speech recognition engine (`System.Speech.Recognition`).

## Dependencies

### Runtime

| Requirement | Notes |
|-------------|-------|
| **Windows 10/11** | WPF desktop app; not supported on Linux or macOS |
| **.NET 10 Desktop Runtime** | Included when you run via SDK; needed only for published builds |
| **Microphone** | Uses the Windows default capture device |
| **Speech language packs** | Install in **Settings → Time & language → Speech**. The language dropdown lists only cultures returned by `SpeechRecognitionEngine.InstalledRecognizers()` |

### Build

| Requirement | Notes |
|-------------|-------|
| **[.NET 10 SDK](https://dotnet.microsoft.com/download/dotnet/10.0)** | Windows x64 recommended |

Verify the SDK:

```bash
dotnet --version
```

### NuGet packages

Restored automatically on build (`dotnet restore`):

| Package | Version | Purpose |
|---------|---------|---------|
| [System.Speech](https://www.nuget.org/packages/System.Speech) | 10.0.8 | Native Windows speech recognition (`System.Speech.Recognition`) |
| [NAudio](https://www.nuget.org/packages/NAudio) | 2.2.1 | Default microphone name and audio device change notifications |

No external STT models, cloud APIs, or AI runtimes are required.

## Build

From the repository root:

```bash
dotnet restore LiveCaptions.sln
dotnet build LiveCaptions.sln
```

Debug output:

```
LiveCaptions/bin/Debug/net10.0-windows/LiveCaptions.exe
```

Release build:

```bash
dotnet build LiveCaptions.sln -c Release
```

Release output:

```
LiveCaptions/bin/Release/net10.0-windows/LiveCaptions.exe
```

Optional self-contained publish (single folder, no separate runtime install on target PC):

```bash
dotnet publish LiveCaptions/LiveCaptions.csproj -c Release -r win-x64 --self-contained
```

Published files are under `LiveCaptions/bin/Release/net10.0-windows/win-x64/publish/`.

## Run

```bash
cd LiveCaptions
dotnet run
```

Or run the executable directly after building:

```bash
./LiveCaptions/bin/Debug/net10.0-windows/LiveCaptions.exe
```

On first run, copy the config template if you do not have a local settings file:

```bash
cp LiveCaptions/appsettings.json.dist LiveCaptions/appsettings.json
```

## Usage

1. Select **Language** (speech recognition culture).
2. Press **Start** or **S** to begin listening.
3. **Double-click** the subtitle area, press **F** or **F11** for full screen.
4. Press **Esc**, **F**, **F11**, or double-click again to exit full screen.

### Keyboard shortcuts

| Key | Action |
|-----|--------|
| **S** | Start (when idle) / Stop (when listening) |
| **D** | Clear subtitles |
| **F** | Toggle full screen |
| **F11** | Toggle full screen |
| **Esc** | Exit full screen |

## Configuration

The selected language is saved automatically to `appsettings.json` under `UserPreferences`.

```json
{
  "SubtitleFontSize": 52,
  "UserPreferences": {
    "InputLanguageCulture": "es-ES"
  }
}
```

- **SubtitleFontSize** — subtitle text size in points (default `52`).
- **InputLanguageCulture** — speech recognition culture (e.g. `es-ES`, `en-US`). Must match an engine installed in Windows.
- The language dropdown is built from installed Windows recognizers (Spanish locales listed first).

`appsettings.json` is gitignored; `appsettings.json.dist` is the committed template.

## Project structure

```
LiveCaptions/
├── Services/
│   ├── SpeechRecognitionService.cs   # Native Windows STT (dictation mode)
│   ├── AppSettingsService.cs
│   └── AudioInputMonitor.cs
├── ViewModels/
│   └── MainViewModel.cs
├── Helpers/
│   └── SpeechLanguageHelper.cs
├── MainWindow.xaml
├── appsettings.json.dist
└── appsettings.json        # Local config (gitignored)
```

## License

MIT (prototype — adjust as needed).
