<p align="center">
  <img src="./src/VoiceInput.App/Assets/codex-voice-input.png" width="190" alt="Codex Voice Input - Windows Codex voice typing, multilingual speech to text and dictation app">
</p>

<h1 align="center">Codex Voice Input</h1>

<p align="center">
  <strong>Turn Codex into a system-wide multilingual voice typing tool for Windows</strong>
</p>

<p align="center">
Codex ASR · ChatGPT speech to text · Windows multilingual dictation · Voice typing for almost any text box
</p>

<p align="center">
  <a href="https://github.com/dimitriy7877-gif/codex-voice-input/releases/latest"><img src="https://img.shields.io/github/v/release/dimitriy7877-gif/codex-voice-input?logo=github" alt="Latest Codex Voice Input release"></a>
  <a href="https://github.com/dimitriy7877-gif/codex-voice-input/actions/workflows/build.yml"><img src="https://img.shields.io/github/actions/workflow/status/dimitriy7877-gif/codex-voice-input/build.yml?branch=main&label=build" alt="Codex Voice Input build status"></a>
  <a href="https://github.com/dimitriy7877-gif/codex-voice-input/actions/workflows/release.yml"><img src="https://img.shields.io/github/actions/workflow/status/dimitriy7877-gif/codex-voice-input/release.yml?label=release" alt="Codex Voice Input release status"></a>
  <a href="./LICENSE"><img src="https://img.shields.io/github/license/dimitriy7877-gif/codex-voice-input" alt="MIT open source license"></a>
  <img src="https://img.shields.io/badge/platform-Windows%2010%2F11%20x64-0078D4?logo=windows" alt="Windows 10 and Windows 11 x64">
</p>

<p align="center">
  <a href="README.md">English</a> ·
  <a href="README.ru.md">Русский</a> ·
  <a href="README.zh-CN.md">中文</a> ·
  <a href="https://github.com/dimitriy7877-gif/codex-voice-input/releases/latest">Download</a>
</p>

> [!WARNING]
> Codex Voice Input is an unofficial open-source project. It is not affiliated with, sponsored by, or endorsed by OpenAI. The project reuses a reverse-engineered Codex Desktop transcription flow. This is not a public, stable API; if Codex Desktop changes its authentication method, request headers, or transcription endpoint, this project may need to be updated.

## Screenshots

<p align="center">
  <img src="./docs/screenshots/capsule-idle.png" width="46%" alt="Compact Codex Voice Input capsule with history button">
  <img src="./docs/screenshots/capsule-recording-active.png" width="46%" alt="Codex multilingual speech to text recording waveform">
</p>

<p align="center">
  <img src="./docs/screenshots/capsule-recording-silent.png" width="46%" alt="Windows Codex voice input silent recording state">
</p>

<p align="center">
  <img src="./docs/screenshots/capsule-history.png" width="46%" alt="Codex Voice Input history popup with copy buttons">
</p>

## Bring Codex speech-to-text to the whole Windows desktop

Codex Voice Input is a system-wide voice input, speech-to-text, and multilingual dictation tool for Windows 10 and Windows 11.

It uses a dedicated Codex profile signed in through Codex CLI and extends the ChatGPT transcription capability used by Codex to browsers, chat applications, code editors, IDEs, documents, note-taking applications, and other common Windows text fields.

You do not need to open a web page, upload recordings manually, or configure a separate OpenAI API key.

Put the cursor in a text field, press the global hotkey, and start speaking:

1. Press the hotkey to start recording.
2. Press it again to stop recording.
3. Codex transcribes your speech automatically.
4. By default, the recognized text is inserted into the active field automatically.
5. Use the history button to copy a recent result, or disable auto-insert if you prefer to review the preview first.

Whether you are writing code comments, describing requirements, replying to messages, capturing ideas, filling forms, or dictating long natural-language text, Codex Voice Input turns speech into editable text quickly.

## Why Codex Voice Input?

### Automatic multilingual recognition without switching languages

Codex Voice Input uses automatic language detection by default.

It supports not only Mandarin and English, but also Japanese, Korean, French, German, Spanish, and other common languages. When you mix languages, mention English product names, use technical terms, or refer to code, you do not need to change the recognition language before every recording.

You can speak naturally:

* "Move this component to a responsive layout."
* "This API response needs error handling."
* "Review Claudio's playback queue tomorrow afternoon."
* "Please summarize this issue and translate it into Chinese."

Language detection, punctuation, and the final text are handled by the current Codex transcription endpoint, making multilingual voice input feel closer to normal speech.

### Better for long sentences and real workflows

Traditional voice input is often optimized for short commands. Codex Voice Input is designed for continuous dictation of complete thoughts.

It works well for:

* Product requirements and feature descriptions
* Code comments and developer documentation
* Git commit messages
* GitHub issues and bug reports
* Prompts for ChatGPT, Claude, and other AI tools
* Emails, chat replies, and support tickets
* Meeting notes and personal notes
* Article drafts and creative ideas

You do not need to break a sentence into short commands. Speak at a natural pace and express the full thought.

### Dictate directly in your current application

Codex Voice Input is not a transcription website that forces you to switch windows repeatedly.

It stays available as a lightweight floating capsule and starts from a global hotkey. When recognition finishes, the text can be inserted directly into the focused input field.

This lets you continue your existing workflow in:

* Browsers such as Chrome, Edge, and Firefox
* Messaging applications such as WeChat, QQ, Discord, Slack, and Telegram
* Development tools such as Visual Studio Code, Visual Studio, and JetBrains IDEs
* Documents and notes in Word, WPS, Notion, and Obsidian
* AI products such as ChatGPT, Claude, and Gemini
* GitHub, GitLab, Jira, and web forms
* Most standard Windows text input controls

For windows that reject simulated input, you can keep the result with the copy button instead.

### Use a dedicated Codex profile without an API key

Codex Voice Input keeps its own Codex profile (by default `%LOCALAPPDATA%\CodexVoiceInput\profiles\chatgpt`) and signs in through the Codex CLI. Your global `~/.codex` profile is not modified.

Open **Settings → Codex** and press **Sign in to Codex**. The app creates the profile, sets `cli_auth_credentials_store = "file"`, runs `codex login` with `CODEX_HOME` pointing to that profile, and opens the ChatGPT sign-in flow.

API-key logins are not supported for voice input; sign in with a ChatGPT account that can use Codex.

You do not need to:

* Create a new OpenAI API key
* Paste and manage keys in the app
* Configure a separate speech recognition service
* Deploy your own transcription server
* Copy audio and recognition results between applications

### Automatic insertion, with optional preview

By default, Codex Voice Input inserts recognized text into the active field as soon as transcription finishes, so you do not need to click the capsule.

If you prefer to review the result first, disable **Auto-insert after transcription** in settings. In manual mode, the capsule shows the preview and lets you:

* Click the result to insert the text into the focused field
* Click the copy button to put the result on the clipboard
* Expand or collapse the preview
* Cancel an unsatisfactory result or record again
* Open the history popup to copy a recent transcription

## Core features

| Feature | Description |
| --- | --- |
| Codex speech-to-text | Reuses the ChatGPT transcription endpoint used by Codex Desktop |
| Global Windows voice input | Works in most common Windows text fields |
| Automatic multilingual recognition | Recognizes Chinese, English, and many common languages |
| Mixed-language input | Supports natural speech containing English terms, product names, and technical expressions |
| Global hotkey | `Ctrl+Alt+Space` by default; click the field and press a new combination in settings |
| Auto-insert after transcription | Inserts text into the active field automatically; enabled by default |
| Compact floating capsule | 140 px idle pill with a history button; expands while recording |
| History popup | Lists recent transcriptions and copies an entry with one click |
| Optional preview | Review the result before inserting when auto-insert is disabled |
| Live volume waveform | Shows recording state based on actual microphone volume |
| Silence feedback | Shows a silent baseline when no clear sound is detected |
| One-click copy | Copy the recognition result to the clipboard |
| Local recognition history | Keeps recent results for copying again |
| Microphone selection | Choose an available recording device in settings |
| Isolated Codex profile | Separate profile with one-click sign-in and automatic token refresh |
| Interface language | System, English, Русский, or 中文 |
| Dark mode | Light and dark interface themes |
| System tray | Stay in the background and open settings quickly |
| Single-instance operation | Prevents duplicate tray icons and hotkey conflicts |
| Automatic recording cleanup | Deletes temporary WAV files after success, failure, or cancellation |
| Self-contained package | Includes the required .NET and Windows App SDK components |

## Who is it for?

### Developers and programmers

Use voice to quickly enter:

* Code comments
* Feature requirements
* README documentation
* Git commit messages
* Pull Request descriptions
* Bug reproduction steps
* Testing notes
* Prompts for AI coding assistants

Automatic multilingual recognition is especially useful when speech mixes Chinese descriptions, English variable names, framework names, and technical terms.

### Heavy users of ChatGPT, Codex, and AI tools

Typing long prompts during extended AI sessions can become tiring.

Codex Voice Input lets you speak complete thoughts and turn them into text for ChatGPT, Claude, Gemini, Codex, or other AI tools, making complex prompts and long context easier and more natural to enter.

### Content creators and writers

When ideas arrive faster than you can type, speak them directly:

* Article outlines
* Video scripts
* Social media copy
* Product descriptions
* Idea notes
* Storylines
* Editing feedback

Create the first draft by voice, then refine it in an editor.

### Office and everyday communication

Useful for email, instant messaging, meeting notes, support tickets, web forms, and other long-text input scenarios where you want less repetitive typing.

### Multilingual users

If you frequently switch between Chinese, English, and other languages, you do not need to select the recognition language before every recording. Just start speaking.

## Download and install

> [!NOTE]
> This repository is a fork of [A3Boy/codex-voice-input](https://github.com/A3Boy/codex-voice-input). Beyond the multilingual interface (English, Russian, Chinese), it adds a dedicated Codex profile with in-app sign-in and automatic token refresh, automatic insertion after transcription, a compact idle capsule, and a history popup. Prebuilt installers are available on the [Releases](https://github.com/dimitriy7877-gif/codex-voice-input/releases/latest) page.

> [!IMPORTANT]
> Before installing, install [Codex CLI](https://developers.openai.com/codex/cli) and make sure your ChatGPT account can use Codex (Plus, Pro, Business, Edu, or Enterprise). Windows 10 2004+ or Windows 11 x64 is required.

### Option 1: Windows one-click installer

Go to [Latest Release](https://github.com/dimitriy7877-gif/codex-voice-input/releases/latest) or use the direct download links:

* [CodexVoiceInput-Setup.exe](https://github.com/dimitriy7877-gif/codex-voice-input/releases/latest/download/CodexVoiceInput-Setup.exe) — recommended installer. Run it and follow the setup wizard.
* [CodexVoiceInput-win-x64.zip](https://github.com/dimitriy7877-gif/codex-voice-input/releases/latest/download/CodexVoiceInput-win-x64.zip) — portable package. Extract and run.
* [SHA256SUMS.txt](https://github.com/dimitriy7877-gif/codex-voice-input/releases/latest/download/SHA256SUMS.txt) — SHA-256 checksums for verifying the downloads.

The one-click installer creates Start menu and desktop shortcuts.

Both the installer and the portable package include the required .NET 8 and Windows App SDK runtime components, so no separate runtime installation is needed.

The installer is not code-signed yet, so Windows SmartScreen may show “Windows protected your PC”. Choose **More info → Run anyway**, or use the portable ZIP.

### Option 2: PowerShell one-line installer

```powershell
powershell -ExecutionPolicy Bypass -c "irm https://github.com/dimitriy7877-gif/codex-voice-input/releases/latest/download/install.ps1 | iex"
```

The installer script will:

1. Fetch the latest GitHub Release.
2. Download the Windows x64 portable package.
3. Verify the ZIP SHA-256 against `SHA256SUMS.txt`.
4. Install to:

```text
%LOCALAPPDATA%\Programs\CodexVoiceInput
```

5. Create a desktop shortcut.
6. Launch Codex Voice Input.

### Option 3: Build from source

Requires Visual Studio 2022 or Visual Studio Build Tools with the .NET desktop development workload, Windows SDK, and .NET 8 SDK. See [Build from source](#build-from-source).

## Quick start

### Step 1: Install Codex CLI

Install Codex CLI and make sure your ChatGPT account has access to Codex (Plus, Pro, Business, Edu, or Enterprise).

### Step 2: Start Codex Voice Input

Open the app. The floating voice capsule appears on the desktop and the app stays in the system tray.

Open **Settings → Codex**, keep the default profile folder (or choose another one), and press **Sign in to Codex**. The app creates the profile, runs `codex login` with its own `CODEX_HOME`, and opens the ChatGPT sign-in flow in your browser. Your global `~/.codex` profile is not modified.

### Step 3: Start voice input

1. Click a text field in a browser, editor, chat app, or document.
2. Press `Ctrl+Alt+Space`.
3. Say what you want to enter.
4. Press `Ctrl+Alt+Space` again to stop recording.
5. Wait for Codex to transcribe your speech.
6. When **Auto-insert after transcription** is enabled (the default), the text is inserted into the active field automatically. If it is disabled, click the result or the copy button.

## Codex profile and sign-in

Codex Voice Input uses its own Codex profile instead of the global `~/.codex` directory:

* Default profile: `%LOCALAPPDATA%\CodexVoiceInput\profiles\chatgpt`.
* The path is stored relative to the app data directory, so moving the application or installing it elsewhere does not break the profile.
* **Sign in to Codex** creates the profile, sets `cli_auth_credentials_store = "file"` in its `config.toml`, and runs `codex login` with `CODEX_HOME` pointing to that profile.
* API-key logins are rejected for voice input; use a ChatGPT sign-in instead.
* When the access token approaches expiry, the app asks `codex app-server` to refresh it through the official Codex flow. If refresh fails, a tray notification asks you to sign in again.
* A launcher named `codex-chatgpt.cmd` is generated in `%LOCALAPPDATA%\CodexVoiceInput\codex-chatgpt.cmd`; it starts Codex with the same profile without changing global environment variables.
* A custom profile folder can be selected with **Browse…**; it is stored as an absolute path.

## How Codex Voice Input works

Codex Desktop sends recordings to a ChatGPT backend transcription endpoint and receives text.

Codex Voice Input reuses that flow and packages it as a Windows desktop voice input tool:

1. Read the Codex login information from the selected profile.
2. Record microphone audio as a WAV file on Windows.
3. Send the request to:

```text
https://chatgpt.com/backend-api/transcribe
```

4. Let the transcription endpoint recognize the speech content and language.
5. Show the preview in the capsule when auto-insert is disabled.
6. Insert the text automatically into the focused Windows control using Win32 `SendInput`, or wait for a click in manual mode.

This project was inspired by the Codex ASR research in [Wangnov/codex-asr](https://github.com/Wangnov/codex-asr).

Codex Voice Input is not a wrapper around `codex-asr` and does not call its executable. The desktop application, recording, floating UI, global hotkey, history, clipboard, and transcription request logic are implemented independently in C#.

## Privacy and security

Codex Voice Input does not operate any relay server and does not send recordings, Codex login information, or recognition history to the project author.

* Codex login information is read from the profile's `auth.json` (default `%LOCALAPPDATA%\CodexVoiceInput\profiles\chatgpt\auth.json`).
* The app does not modify the global `~/.codex` profile or set a global `CODEX_HOME`.
* The app does not copy or separately store the Codex access token.
* During transcription, the access token is sent only as authentication to the ChatGPT transcription endpoint.
* Microphone recordings are sent directly to the ChatGPT transcription endpoint.
* Recordings are not uploaded to a server controlled by the project author.
* Temporary WAV files are deleted automatically after completion, failure, or cancellation.
* The app cleans up old recordings when it starts.
* Recognition history is stored locally.
* Configuration files and logs are stored locally.
* The log file has a size limit to prevent unbounded growth.

Do not upload any of the following to public issues:

* `.codex/auth.json` or `%LOCALAPPDATA%\CodexVoiceInput\profiles\chatgpt\auth.json`
* Codex access tokens
* Private recordings
* Recognition history
* Raw logs containing personal paths or private content

See [SECURITY.md](SECURITY.md) for more security boundaries.

## System requirements

* Windows 10 2004+ or Windows 11
* Windows x64 device
* A working microphone
* Installed Codex CLI
* A profile signed in to Codex with a ChatGPT account
* An account with access to the transcription capability used by Codex
* Network access to `chatgpt.com`

## Known limitations

* This is an unofficial reverse-engineered project, not an official OpenAI product or public API.
* The Codex transcription endpoint, authentication format, and request headers may change as Codex Desktop updates.
* The project may stop working temporarily until it is adapted to a new endpoint.
* It is not a complete Windows TSF input method.
* Text insertion relies on Win32 `SendInput`.
* Voice input requires a ChatGPT sign-in in the app profile; API-key-only Codex sessions cannot be used.
* Elevated windows, secure desktops, some terminals, and special controls may reject simulated input.
* When a window cannot accept direct input, use the copy button to get the transcription.
* Multilingual speech, technical terms, and product names may be affected by microphone quality, background noise, network conditions, and endpoint state.
* Currently Windows x64 is the only supported platform.

## Local data locations

```text
Config:          %LOCALAPPDATA%\CodexVoiceInput\config.json
Codex profile:   %LOCALAPPDATA%\CodexVoiceInput\profiles\chatgpt
History:         %LOCALAPPDATA%\CodexVoiceInput\history.json
Log:             %LOCALAPPDATA%\CodexVoiceInput\codex-voice-input.log
Temporary audio: %TEMP%\CodexVoiceInput
Install dir:     %LOCALAPPDATA%\Programs\CodexVoiceInput
```

## Build from source

Requires Visual Studio 2022 or Visual Studio Build Tools with:

* .NET desktop development workload
* Windows SDK
* .NET 8 SDK

Build:

```powershell
.\build.ps1 -Configuration Debug
```

Run:

```powershell
.\run.ps1
```

Tests:

```powershell
dotnet run --project .\tests\HotkeyContract\HotkeyContract.csproj
dotnet run --project .\tests\TextPostProcessorContract\TextPostProcessorContract.csproj
dotnet run --project .\tests\ClipboardContract\ClipboardContract.csproj
dotnet run --project .\tests\LocalizationContract\LocalizationContract.csproj
dotnet run --project .\tests\CodexProfileContract\CodexProfileContract.csproj
Get-ChildItem .\scripts\test-*-contract.ps1 | ForEach-Object { & $_.FullName }
```

Build release package:

```powershell
.\package.ps1
```

## FAQ

### Can Codex be used for Windows voice input?

The transcription capability inside Codex Desktop is normally tied to a specific app workflow. Codex Voice Input packages that flow as a Windows desktop tool so it can serve most common text fields through a global hotkey.

### How do I use Codex speech-to-text on Windows?

Install Codex CLI and Codex Voice Input. Open **Settings → Codex** and press **Sign in to Codex** to create the dedicated profile. Then put the cursor in a text field, press `Ctrl+Alt+Space` to record, and press it again to finish. The text is inserted automatically by default.

### What if the global hotkey is already used by another application?

Codex Voice Input shows a tray notification when it cannot register the configured hotkey. Open **Settings**, click the **Global hotkey** field, press another combination (for example `Ctrl+Shift+Space`), and press **Save**.

### What languages does Codex Voice Input support?

The app uses automatic language detection by default. It can handle Chinese, English, Japanese, Korean, French, German, Spanish, and many other common languages.

Mixed Chinese and English speech, technical terms, product names, and code-related expressions can also be dictated directly without switching languages each time. Exact results depend on the current transcription endpoint and recording quality.

### Does Codex Voice Input require an OpenAI API key?

No. The app uses a dedicated Codex profile signed in through the Codex CLI with a ChatGPT account. API-key logins are not used for voice input.

### Is Codex Voice Input free?

Codex Voice Input itself is released as open source under the MIT License. Using transcription requires a ChatGPT account that can use Codex (Plus, Pro, Business, Edu, or Enterprise).

### Can I use it in WeChat, a browser, and VS Code?

It works in most ordinary Windows text fields, including common browsers, chat apps, document tools, Visual Studio Code, and many IDEs.

Some elevated windows, secure desktops, special terminals, or custom input controls may block `SendInput`. In that case, copy the result and paste it manually.

### Is it a full Windows input method?

It provides a system-level input experience, but it is not currently a complete TSF-based Windows input method and does not appear in the Windows language/input switcher.

It starts recording with a global hotkey and writes text into the active window using Win32 input simulation.

### Where are recordings uploaded?

Recordings are sent directly to the ChatGPT transcription endpoint and do not pass through a relay server controlled by the project author.

Temporary WAV files are deleted after recognition completes, fails, or is cancelled.

### Is this an official OpenAI project?

No. Codex Voice Input is an unofficial open-source project and is not affiliated with, sponsored by, or endorsed by OpenAI.

### What if the Codex transcription endpoint stops working?

Because the project uses a reverse-engineered, non-public flow, the endpoint may change with Codex Desktop updates. The project will try to follow new authentication formats, request headers, or endpoints as needed, but long-term stability is not guaranteed.

## Roadmap

* Adapt faster to Codex Desktop endpoint changes
* Improve the wake-up experience on a second launch
* Add more intuitive demo GIFs
* Improve error messages and login-expiry recovery guidance
* Continue reducing the self-contained package size
* Improve text input compatibility with more Windows applications

## Acknowledgements

* [Wangnov/codex-asr](https://github.com/Wangnov/codex-asr): reference research on the Codex ASR and transcription flow.
* [NAudio](https://github.com/naudio/NAudio): Windows microphone recording support.
* Microsoft WinUI 3 / Windows App SDK: Windows desktop UI and system integration.

## License

[MIT](LICENSE)

Third-party notices are listed in [THIRD_PARTY_NOTICES.md](THIRD_PARTY_NOTICES.md).
