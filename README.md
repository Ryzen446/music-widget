# Music Widget — Music Player for Windows

**[Download for Windows x64](https://github.com/Ryzen446/music-widget/releases/latest/download/MusicWidget-Setup.exe)** · [Portable ZIP](https://github.com/Ryzen446/music-widget/releases/latest/download/MusicWidget-Native-Portable.zip) · [Release notes](https://github.com/Ryzen446/music-widget/releases/latest) · [Screenshots](#screenshots) · [Français](README.fr.md)

Keep a small, always-on-top music player beside your work or game. Play MP3, FLAC, WAV and M4A files offline, build playlists and control playback with global shortcuts. Music Widget is free and open source, built with C# and WPF.

![Music Widget on Windows with a rose Minimalist player and a blue Compact player with an audio visualizer](docs/screenshots/hero.webp)

## Quick start

1. Run **[MusicWidget-Setup.exe](https://github.com/Ryzen446/music-widget/releases/latest/download/MusicWidget-Setup.exe)** on 64-bit Windows 10 (1809 or later) or Windows 11. Setup checks for .NET Framework 4.8 and installs the app for your account. For local playback only, clear the optional YouTube tools checkbox.
2. Choose **⋯ → Add music → Link or file** and select your audio files. Open **Library** to create your first playlist.
3. Press **Ctrl+Shift+M** to hide or show the player. Right-click the icon by the Windows clock to open the music folder, start with Windows or quit.

Prefer the [portable build](https://github.com/Ryzen446/music-widget/releases/latest/download/MusicWidget-Native-Portable.zip)? Extract the ZIP into a writable folder and run `MusicWidget.exe`.

## What you can do

- **Pick a layout.** Minimalist fits on a single line and offers six screen positions. Compact adds an audio visualizer and a draggable, resizable window.
- **Tint the glass.** Choose presets, a custom color or a slowly changing RGB aura. Buttons, menus, sliders and progress bars follow your aura. Turn off Liquid Glass or reduce motion in Settings. Windows 11 can add system blur when transparency is available.
- **Organize local music.** Search your library, batch-add tracks to playlists and reorder them by dragging or with the keyboard. Browsing a playlist leaves your current track playing.
- **Control playback from anywhere.** Cycle between repeat list, repeat track and repeat off in either layout. Set global shortcuts for show/hide, play/pause, next track, volume and quit. Adjust playback speed, set a sleep timer and pin the player above other windows.
- **Find music in the player.** With the optional online tools, search public YouTube results with thumbnails, listen before saving, and choose the library or an existing playlist. The download panel shows byte progress when a total size is available.

## Screenshots

These are English captures of the native Windows app in **6.1.9**. Tracks, playlists, search results, download progress and visualizer levels use demo data. Select an image to see it at full size.

### Minimalist and Compact

[![The Minimalist player in violet, blue, mint, rose, amber and silver](docs/screenshots/minimalist-auras.webp)](docs/screenshots/minimalist-auras.webp)

| Minimalist | Volume |
| --- | --- |
| [![Single-line mini player with repeat, volume, playback and a progress strip](docs/screenshots/minimalist.webp)](docs/screenshots/minimalist.webp) | [![Glass volume slider and mute control in mint](docs/screenshots/volume.webp)](docs/screenshots/volume.webp) |
| **Player menu** | **Compact menu** |
| [![Rose menu for settings, library, next track, adding music and hiding the widget](docs/screenshots/glass-menu.webp)](docs/screenshots/glass-menu.webp) | [![Translucent menu above the violet Compact player](docs/screenshots/compact-menu.webp)](docs/screenshots/compact-menu.webp) |

[![Compact Windows audio player in six colors, with an audio visualizer and playback controls](docs/screenshots/compact-auras.webp)](docs/screenshots/compact-auras.webp)

### Library and playlists

| Library | Playlist actions |
| --- | --- |
| [![Local library with playlist tabs, search and drag handles](docs/screenshots/library.webp)](docs/screenshots/library.webp) | [![Remove a track from one playlist or add it to another](docs/screenshots/track-menu.webp)](docs/screenshots/track-menu.webp) |
| **Select multiple tracks** | **Rename a playlist** |
| [![Select several songs to add to a playlist](docs/screenshots/playlist-picker.webp)](docs/screenshots/playlist-picker.webp) | [![Edit the name of a playlist](docs/screenshots/rename.webp)](docs/screenshots/rename.webp) |

### Add music

| Search and preview | Link or file |
| --- | --- |
| [![Search results with thumbnails and preview controls](docs/screenshots/search.webp)](docs/screenshots/search.webp) | [![Import audio files or enter a link](docs/screenshots/add-music.webp)](docs/screenshots/add-music.webp) |
| **Choose a destination** | **Download progress** |
| [![Choose a playlist or save to All](docs/screenshots/download-destination.webp)](docs/screenshots/download-destination.webp) | [![Progress bar with downloaded and total size](docs/screenshots/download.webp)](docs/screenshots/download.webp) |

### Settings and shortcuts

| Liquid Glass color picker | Screen position |
| --- | --- |
| [![Choose a layout, a fixed glass tint or Soft RGB](docs/screenshots/aura-picker.webp)](docs/screenshots/aura-picker.webp) | [![Six desktop positions for the mini player](docs/screenshots/positions.webp)](docs/screenshots/positions.webp) |
| **Repeat modes** | **Global shortcuts** |
| [![Repeat the list, repeat a single song or turn repeat off](docs/screenshots/repeat-menu.webp)](docs/screenshots/repeat-menu.webp) | [![Keyboard controls for playback, volume and widget visibility](docs/screenshots/shortcuts.webp)](docs/screenshots/shortcuts.webp) |
| **Compact player** | **Windows tray menu** |
| [![Compact layout with visualizer, shuffle and repeat buttons](docs/screenshots/compact.webp)](docs/screenshots/compact.webp) | [![System tray menu with startup, music folder and quit commands](docs/screenshots/tray.png)](docs/screenshots/tray.png) |

## Optional online tools

If you skipped the optional tools during setup, open **⋯ → Add music** and select **Enable online tools**. The app downloads missing copies of yt-dlp, Deno, FFmpeg and ffprobe and verifies their SHA-256 checksums. It stores the tools in `%LOCALAPPDATA%\MusicWidget\Data\bin` for the installed app or in `bin` beside the portable player. Local audio and playlists are available immediately.

You can also place your own copies of the tools in the matching `bin` folder. [yt-dlp releases](https://github.com/yt-dlp/yt-dlp/releases/latest) · [yt-dlp JavaScript runtime setup](https://github.com/yt-dlp/yt-dlp/wiki/EJS) · [FFmpeg downloads](https://ffmpeg.org/download.html)

**Add music → Search** queries public YouTube results. **Link or file** accepts local files, a YouTube URL or a Spotify track link. Spotify gives the widget public track metadata to look for a matching YouTube result. Use the download feature for media you have permission to save.

## Local data and background playback

The app works without a sign-in or personal API key. The installed app keeps playlists, settings and imported audio under `%LOCALAPPDATA%\MusicWidget\Data`. Uninstalling preserves this folder. The portable app stores its data in the extracted folder. Online search, previews and imports contact the relevant services and their thumbnail or audio hosts when used.

If you used a previous portable release, you can copy `musique`, `playlists.json` and `settings.json` from its folder to the installed app’s data directory while Music Widget is closed. If that destination already contains a library, keep a copy before replacing any files.

When the widget is hidden, audio continues and the progress bar stops refreshing until you bring it back. Title animation, RGB cycling and the visualizer pause when their surfaces are inactive. Automatic language follows supported Windows languages and uses English otherwise.

## Build from source

Build the native C# and WPF executable with Windows PowerShell 5.1 and .NET Framework 4.8 or later on x64 Windows.

```powershell
powershell -NoProfile -ExecutionPolicy Bypass -File .\native\Build-Native.ps1
.\artifacts\native\MusicWidget.exe
```

See the [installer build instructions](installer/README.md) and [startup benchmark](experimental/benchmark/README.md).

## License and credits

Music Widget is released under the [MIT License](LICENSE). The native WPF controls recreate the Liquid Glass styles from the previous Open Glass UI release. Sources for the previous renderer and its dependency notices are available in the repository. [Open Glass UI](https://github.com/moekoelueker/open-glass-ui) · [Frontend licenses](frontend/licenses) · [WebView2 notices](lib/webview2)
