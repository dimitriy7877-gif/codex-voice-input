# Changelog

## 0.2.4 - 2026-12-21

### Fixed

- Recover recording without restarting when a recording start fails (for example, if the temporary folder was removed): the recorder recreates its folder, rolls back partial state, and reports localized errors.
- Store temporary recordings under `%LOCALAPPDATA%\CodexVoiceInput\tmp` instead of the system temp folder.
- Stop showing a misleading "Codex login has expired" message for HTTP 403 or proxy/network failures; show distinct messages for region/proxy blocks, access errors, network failures, and missing or damaged `auth.json`.
- Preserve the working Codex `auth.json` when signing in again is cancelled or fails: `codex login` now runs in a temporary profile, and the new `auth.json` is installed atomically only after a successful sign-in.
- Show a sign-in progress message instead of "Codex login file not found" while a sign-in is pending.

### Added

- Retry transcription once after refreshing an expired token on HTTP 401.
- Log structured recognition errors with category, HTTP status, host, proxy source, and exception chain while masking proxy credentials.
- Add recognition error contract tests and Codex staged sign-in tests.

## 0.2.3 - 2026-12-21

### Added

- Capture the global hotkey directly in Settings: click the hotkey field and press the desired key combination.

## 0.2.2 - 2026-12-21

### Fixed

- Sign in to Codex no longer fails when the configured global hotkey cannot be registered; the Codex sign-in button now works even if another application owns the hotkey.
- Show settings errors on the Codex tab instead of hiding them on the Settings tab.
- Show a tray notification at startup when the configured global hotkey is already used by another application.

## 0.2.1 - 2026-12-21

### Fixed

- Disable the PowerShell progress bar while `install.ps1` downloads the release ZIP, which previously made the one-line installer appear to hang.

### Changed

- Print a short download message from `install.ps1` before the ZIP download starts.

## 0.2.0 - 2026-12-21

### Added

- Add a language selector with System, English, Russian, and Chinese interface translations.
- Add English, Russian, and Chinese README pages, plus Russian security and contribution guides.
- Add localization contract tests and run them in CI.
- Add an isolated Codex profile with a Settings → Codex tab, one-click `codex login`, profile path selection, and a `codex-chatgpt.cmd` launcher.
- Refresh expired ChatGPT tokens through `codex app-server` and show a tray notification when refresh fails.
- Add Codex profile contract tests.
- Add automatic insertion after transcription, enabled by default, with a setting to switch back to manual preview insertion.
- Make the idle capsule compact, remove the idle hint text, and add a history popup with one-click copying.

### Changed

- Localize capsule states, tray menu items, settings controls, clipboard errors, hotkey validation, microphone errors, and transcription errors.
- Use a Segoe UI Variable font for the floating capsule so Latin and Cyrillic text renders consistently.
- Read transcription authentication from the selected Codex profile instead of the global `~/.codex` path.

## 0.1.2 - 2026-07-14

### Fixed

- Prevent clipboard contention or WinRT clipboard failures from terminating the application.
- Replace direct WinRT clipboard writes with a retried Win32 Unicode clipboard service.
- Preserve literal words such as `空格`, `逗号`, and `句号` instead of replacing them globally.
- Reject shortcuts containing multiple ordinary keys and suppress key-repeat hotkey events.
- Map Codex authentication, throttling, and other HTTP failures from status codes.
- Delete stale temporary WAV files at startup and cap the diagnostic log at 5 MB.

### Added

- Add a self-contained one-click Windows installer with desktop and Start menu shortcuts.
- Bundle the .NET 8 runtime in both installer and portable distributions.
- Enforce a lightweight named-mutex single instance.

### Removed

- Remove the unused native and TSF placeholder projects.

## 0.1.1 - 2026-07-14

### Added

- Original Codex Voice Input application icon and consistent product naming.
- Public Windows CI and tag-driven GitHub Release automation.
- SHA-256 checksums and a PowerShell installer for release assets.
- Chinese and English project documentation, security policy, contribution guide, and issue templates.

### Changed

- Extracted the application from the Claudio monorepo into a standalone repository.
- Made build scripts independent from private workspace paths and local NuGet configuration.

## 0.1.0 - 2026-07-14

Initial public Windows release.

### Added

- Floating WinUI 3 voice-input capsule with edge docking.
- Live microphone waveform, Codex transcription, preview, copy, history, and text injection.
- Runtime hotkey and microphone switching.
- Automatic temporary recording cleanup.
