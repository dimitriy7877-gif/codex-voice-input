# Участие в проекте

[English](CONTRIBUTING.md) · [Русский](CONTRIBUTING.ru.md)

Предложения и исправления приветствуются через Issue и Pull Request.

1. Не прикладывайте токены Codex, `auth.json`, аудиозаписи, историю распознавания или журналы.
2. Проект ориентирован на Windows x64; предложения по другим платформам принимаются только с протестированной реализацией.
3. Перед открытием Pull Request запустите контрактные тесты и Release-сборку.

```powershell
dotnet run --project .\tests\HotkeyContract\HotkeyContract.csproj
dotnet run --project .\tests\TextPostProcessorContract\TextPostProcessorContract.csproj
dotnet run --project .\tests\ClipboardContract\ClipboardContract.csproj
dotnet run --project .\tests\LocalizationContract\LocalizationContract.csproj
dotnet run --project .\tests\CodexProfileContract\CodexProfileContract.csproj
Get-ChildItem .\scripts\test-*-contract.ps1 | ForEach-Object { & $_.FullName }
.\build.ps1 -Configuration Release
```
