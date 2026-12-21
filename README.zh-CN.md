<p align="center">
  <img src="./src/VoiceInput.App/Assets/codex-voice-input.png" width="190" alt="Codex Voice Input - Windows Codex voice typing, multilingual speech to text and dictation app">
</p>

<h1 align="center">Codex Voice Input</h1>

<p align="center">
  <strong>把 Codex 变成 Windows 全局多语言语音输入工具</strong>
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
  <a href="https://github.com/dimitriy7877-gif/codex-voice-input/releases/latest">下载 / Download</a>
</p>

> [!WARNING]
> Codex Voice Input 是非官方开源项目，与 OpenAI 无隶属、赞助或背书关系。项目复用逆向研究得到的 Codex Desktop 转写流程，并非公开稳定 API。如果 Codex Desktop 的认证方式、请求头或转写端点发生变化，本项目可能需要跟随更新。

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

# 中文

## 把 Codex 语音转文字带到整个 Windows 桌面

Codex Voice Input 是一款面向 Windows 10 和 Windows 11 的全局语音输入、语音转文字和多语言听写工具。

它使用通过 Codex CLI 登录的独立 Codex 配置，并将 Codex 使用的 ChatGPT 语音转写能力扩展到浏览器、聊天软件、代码编辑器、IDE、文档、笔记软件和其他常用 Windows 输入框。

不需要先打开网页，不需要手动上传录音，也不需要额外配置 OpenAI API Key。

只需把光标放进输入框，按下全局快捷键，然后直接说话：

1. 按快捷键开始录音。
2. 再按一次停止录音。
3. Codex 自动完成语音识别。
4. 默认情况下，识别结果会自动插入当前输入框。
5. 历史记录按钮可以复制最近的结果；如果希望先检查文字，请关闭自动插入。

无论你是在写代码注释、整理需求、回复消息、记录灵感、填写表单，还是输入一段较长的自然语言，Codex Voice Input 都能把语音快速变成可编辑文字。

## 为什么选择 Codex Voice Input

### 多语言自动匹配，无需来回切换识别语言

Codex Voice Input 默认使用自动语言识别。

它不只适用于普通话和英语，还可以处理日语、韩语、法语、德语、西班牙语等多种常见语言。遇到中英混说、英文产品名、技术术语、软件名称和代码相关表达时，也不需要每次录音前手动修改语言设置。

你可以自然地说：

* “帮我把这个 component 改成 responsive layout。”
* “这个 API response 需要增加 error handling。”
* “明天下午 review 一下 Claudio 的 playback queue。”
* “Please summarize this issue，然后翻译成中文。”

语言识别、标点和文本结果由当前 Codex 转写端点自动处理，让多语言语音输入更接近日常说话方式。

### 更适合长句、连续表达和真实工作流

传统语音输入经常更适合短命令，而 Codex Voice Input 更强调完整想法的连续口述。

它适合输入：

* 产品需求和功能说明
* 代码注释和开发文档
* Git 提交说明
* GitHub Issue 和 Bug 报告
* ChatGPT、Claude 和其他 AI 对话内容
* 邮件、聊天回复和工单说明
* 会议记录和个人笔记
* 文章草稿和创作灵感

你不需要刻意把一句话拆成多个短命令，可以直接按照自然语速表达完整想法。

### 在当前应用中直接完成语音输入

Codex Voice Input 不是一个要求你反复切换窗口的音频转写网站。

它以轻量悬浮胶囊的形式常驻桌面，通过全局快捷键随时启动。识别完成后，文字可以直接进入当前获得焦点的输入框。

这意味着你可以在以下应用中继续原来的工作流：

* Chrome、Edge、Firefox 等浏览器
* 微信、QQ、Discord、Slack、Telegram 等聊天软件
* Visual Studio Code、Visual Studio、JetBrains IDE 等开发工具
* Word、WPS、Notion、Obsidian 等文档和笔记工具
* ChatGPT、Claude、Gemini 等 AI 产品
* GitHub、GitLab、Jira 和各种网页表单
* 大多数普通 Windows 文本输入控件

对于不接受模拟输入的特殊窗口，也可以使用复制按钮保留识别结果。

### 使用独立 Codex 配置，无需 API Key

Codex Voice Input 使用自己的 Codex 配置（默认 `%LOCALAPPDATA%\CodexVoiceInput\profiles\chatgpt`），并通过 Codex CLI 登录。全局 `~/.codex` 配置不会被修改。

打开 **设置 → Codex**，点击 **“登录 Codex”**。应用会创建配置，写入 `cli_auth_credentials_store = "file"`，使用指向该配置的 `CODEX_HOME` 运行 `codex login`，并在浏览器中打开 ChatGPT 登录流程。

语音输入不支持 API Key 登录，请使用可以访问 Codex 的 ChatGPT 账号。

你不需要：

* 创建新的 OpenAI API Key
* 在软件中粘贴和管理密钥
* 配置单独的语音识别服务
* 搭建自己的转写服务器
* 在多个软件之间复制音频和识别结果

### 自动插入，也可选择先预览

默认情况下，转写完成后 Codex Voice Input 会立即把文字插入当前输入框，不需要再点击胶囊。

如果希望先检查结果，请在设置中关闭 **“识别后自动插入”**。手动模式下，胶囊会显示预览，你可以：

* 点击结果，将文字输入当前焦点
* 点击复制按钮，把结果放入剪贴板
* 展开或收起预览
* 取消不满意的结果或重新录音
* 打开历史记录窗口，复制最近一次转写

## 核心功能

| 功能             | 说明                                 |
| -------------- | ---------------------------------- |
| Codex 语音转文字    | 复用 Codex Desktop 使用的 ChatGPT 转写端点  |
| Windows 全局语音输入 | 在大多数常用 Windows 输入框中使用              |
| 多语言自动识别        | 自动识别中文、英文及多种常见语言                   |
| 混合语言输入         | 支持包含英文术语、产品名和技术表达的自然口述             |
| 全局快捷键          | 默认 `Ctrl+Alt+Space`；在设置中点击输入框并按下新的组合键 |
| 识别后自动插入        | 自动把文字插入当前输入框；默认开启                  |
| 紧凑浮动胶囊         | 空闲时 140 px 宽，带历史记录按钮；录音时展开           |
| 历史记录窗口         | 列出最近的转写，点击即可复制                     |
| 可选预览           | 关闭自动插入后，可先检查结果再输入                   |
| 实时音量波形         | 根据真实麦克风音量显示录音状态                    |
| 静音状态反馈         | 没有检测到明显声音时显示静音基线                   |
| 一键复制           | 将转写结果复制到剪贴板                        |
| 本地识别历史         | 保存最近识别结果，方便再次复制                    |
| 麦克风选择          | 在设置中切换可用录音设备                       |
| 独立 Codex 配置      | 独立配置，支持应用内登录和 Token 自动刷新            |
| 界面语言           | 系统、English、Русский、中文              |
| 深色模式           | 支持浅色和深色界面                          |
| 系统托盘           | 可以长期驻留后台并快速打开设置                    |
| 单实例运行          | 防止重复托盘图标和快捷键冲突                     |
| 自动清理录音         | 完成、失败或取消后自动删除临时 WAV                |
| 自包含安装          | 安装包已包含所需 .NET 和 Windows App SDK 组件 |

## 适合哪些人

### 开发者和程序员

通过语音快速输入：

* 代码注释
* 功能需求
* README 文档
* Git commit message
* Pull Request 描述
* Bug 复现步骤
* 测试说明
* AI 编程助手提示词

多语言自动匹配特别适合同时包含中文描述、英文变量名、框架名称和技术术语的开发语境。

### ChatGPT、Codex 和 AI 工具重度用户

长时间使用 AI 对话时，键盘输入大量提示词容易疲劳。

Codex Voice Input 可以把完整想法直接口述成文字，再输入 ChatGPT、Claude、Gemini、Codex 或其他 AI 工具，让复杂提示词和长篇上下文输入更快、更自然。

### 内容创作者和写作者

当想法出现得比打字更快时，可以直接说出：

* 文章大纲
* 视频脚本
* 社交媒体文案
* 产品介绍
* 灵感笔记
* 故事情节
* 修改意见

先通过语音完成初稿，再进入编辑器精修。

### 办公和日常沟通用户

适合邮件、即时消息、会议记录、客服工单、网页表单和各种长文本输入场景，减少重复打字。

### 多语言用户

对于需要频繁输入中文、英文和其他语言的用户，不必每次手动选择识别语言，可以直接开始说话。

## 下载与安装

> [!NOTE]
> 本仓库是 [A3Boy/codex-voice-input](https://github.com/A3Boy/codex-voice-input) 的 fork。除了多语言界面（English、Русский、中文）外，还新增了带应用内登录和 Token 自动刷新的独立 Codex 配置、识别后自动插入、紧凑空闲胶囊和历史记录窗口。预构建安装包可在 [Releases](https://github.com/dimitriy7877-gif/codex-voice-input/releases/latest) 页面下载。

> [!IMPORTANT]
> 安装前请先安装 [Codex CLI](https://developers.openai.com/codex/cli)，并确认你的 ChatGPT 账号可以使用 Codex（Plus、Pro、Business、Edu 或 Enterprise）。需要 Windows 10 2004+ 或 Windows 11 x64。

### 方法一：Windows 一键安装包

前往 [Latest Release](https://github.com/dimitriy7877-gif/codex-voice-input/releases/latest)，或使用直接下载链接：

* [CodexVoiceInput-Setup.exe](https://github.com/dimitriy7877-gif/codex-voice-input/releases/latest/download/CodexVoiceInput-Setup.exe)：推荐版本，双击后按安装向导完成安装。
* [CodexVoiceInput-win-x64.zip](https://github.com/dimitriy7877-gif/codex-voice-input/releases/latest/download/CodexVoiceInput-win-x64.zip)：便携版，解压后直接运行。
* [SHA256SUMS.txt](https://github.com/dimitriy7877-gif/codex-voice-input/releases/latest/download/SHA256SUMS.txt)：用于校验下载文件的 SHA-256。

一键安装包会创建开始菜单和桌面快捷方式。

安装包和便携版均包含所需的 .NET 8 与 Windows App SDK 运行组件，不需要用户额外安装运行时。

安装包目前未进行代码签名，Windows SmartScreen 可能显示“Windows protected your PC”。请选择 **More info → Run anyway**，或直接使用便携版 ZIP。

### 方法二：PowerShell 一行安装

```powershell
powershell -ExecutionPolicy Bypass -c "irm https://github.com/dimitriy7877-gif/codex-voice-input/releases/latest/download/install.ps1 | iex"
```

安装脚本会：

1. 获取最新 GitHub Release。
2. 下载 Windows x64 便携包。
3. 根据 `SHA256SUMS.txt` 校验 ZIP 的 SHA-256。
4. 安装到：

```text
%LOCALAPPDATA%\Programs\CodexVoiceInput
```

5. 创建桌面快捷方式。
6. 启动 Codex Voice Input。

### 方法三：从源码构建

需要 Visual Studio 2022 或 Visual Studio Build Tools，并安装 .NET desktop development workload、Windows SDK 和 .NET 8 SDK。详见[从源码构建](#从源码构建)。

## 快速开始

### 第一步：安装 Codex CLI

安装 Codex CLI，并确认你的 ChatGPT 账号可以使用 Codex（Plus、Pro、Business、Edu 或 Enterprise）。

### 第二步：启动 Codex Voice Input

打开应用后，浮动语音胶囊会出现在桌面上，同时应用进入系统托盘。

打开 **设置 → Codex**，保留默认配置文件夹（或选择其他文件夹），然后点击 **“登录 Codex”**。应用会创建配置、使用自己的 `CODEX_HOME` 运行 `codex login`，并在浏览器中打开 ChatGPT 登录流程。全局 `~/.codex` 配置不会被修改。

### 第三步：开始语音输入

1. 点击浏览器、编辑器、聊天软件或文档中的输入框。
2. 按下 `Ctrl+Alt+Space`。
3. 直接说出要输入的内容。
4. 再按一次 `Ctrl+Alt+Space` 停止录音。
5. 等待 Codex 完成语音转文字。
6. 启用 **“识别后自动插入”**（默认）时，文字会自动插入当前输入框；关闭时，点击识别结果或复制按钮。

## Codex 配置与登录

Codex Voice Input 使用独立的 Codex 配置，而不是全局 `~/.codex` 目录：

* 默认配置：`%LOCALAPPDATA%\CodexVoiceInput\profiles\chatgpt`。
* 路径以应用数据目录为基准相对存储，移动应用或安装到其他位置不会破坏配置。
* 点击 **“登录 Codex”** 会创建配置，在其 `config.toml` 中写入 `cli_auth_credentials_store = "file"`，并使用指向该配置的 `CODEX_HOME` 运行 `codex login`。
* 语音输入不支持 API 密钥登录，请使用 ChatGPT 登录。
* 当 access token 接近过期时，应用会通过 `codex app-server` 调用 Codex 的官方刷新流程；如果刷新失败，会在托盘显示通知，提示重新登录。
* 在 `%LOCALAPPDATA%\CodexVoiceInput\codex-chatgpt.cmd` 生成 `codex-chatgpt.cmd`，用于以同一配置启动 Codex，不会修改全局环境变量。
* 可以通过 **“浏览…”** 选择自定义配置文件夹；自定义路径会以绝对路径保存。

## Codex Voice Input 的工作原理

Codex Desktop 内部会将录音发送到 ChatGPT 后端转写端点并获取文本。

Codex Voice Input 复用了这一流程，并将它包装成 Windows 桌面语音输入工具：

1. 从所选配置中读取 Codex 登录信息。
2. 使用 Windows 麦克风录制 WAV 音频。
3. 请求：

```text
https://chatgpt.com/backend-api/transcribe
```

4. 由转写端点识别语音内容和语言。
5. 关闭自动插入时，在胶囊中显示预览。
6. 通过 Win32 `SendInput` 自动把文本写入当前获得焦点的输入框，或在手动模式下等待点击。

本项目参考并致谢 [Wangnov/codex-asr](https://github.com/Wangnov/codex-asr) 对 Codex 转写流程的研究。

Codex Voice Input 不是 `codex-asr` 的包装器，也不会调用它的可执行文件。桌面应用、录音、浮动 UI、全局快捷键、历史记录、剪贴板和转写请求逻辑均使用 C# 独立实现。

## 隐私与安全

Codex Voice Input 不运营任何中转服务器，也不会把录音、Codex 登录信息或识别历史发送给项目作者。

* Codex 登录信息从配置中的 `auth.json` 读取（默认 `%LOCALAPPDATA%\CodexVoiceInput\profiles\chatgpt\auth.json`）。
* 应用不会修改全局 `~/.codex` 配置，也不会设置全局 `CODEX_HOME`。
* 应用不会复制或单独保存 Codex 访问令牌。
* 转写时，访问令牌只作为认证信息发送到 ChatGPT 转写端点。
* 麦克风录音直接发送到 ChatGPT 转写端点。
* 录音不会先上传到项目作者控制的服务器。
* 临时 WAV 会在完成、失败或取消后自动删除。
* 应用启动时会清理遗留的旧录音文件。
* 识别历史保存在本机。
* 配置文件和运行日志保存在本机。
* 日志文件设有大小限制，避免无限增长。

请勿在公开 Issue 中上传：

* `.codex/auth.json` 或 `%LOCALAPPDATA%\CodexVoiceInput\profiles\chatgpt\auth.json`
* Codex Access Token
* 私人录音
* 识别历史
* 包含个人路径或私人内容的原始日志

更多安全边界请阅读 [SECURITY.md](SECURITY.md)。

## 系统要求

* Windows 10 2004+ 或 Windows 11
* Windows x64 设备
* 可用的麦克风
* 已安装 Codex CLI
* 已使用 ChatGPT 账号登录 Codex 的配置
* 当前账户可以访问 Codex 使用的转写能力
* 网络可以访问 `chatgpt.com`

## 已知限制

* 本项目是非官方逆向项目，不是 OpenAI 官方产品或公开 API。
* Codex 转写端点、认证格式和请求头可能随 Codex Desktop 更新发生变化。
* 当接口发生变化时，项目可能暂时失效，直到完成适配。
* 当前不是完整的 Windows TSF 输入法。
* 文本输入依赖 Win32 `SendInput`。
* 管理员权限窗口、安全桌面、部分终端和特殊输入控件可能拒绝模拟输入。
* 遇到无法直接输入的窗口时，可以使用复制按钮获取识别结果。
* 多语言混说、专业术语和产品名称的效果可能受到麦克风、环境噪声、网络和转写端点状态影响。
* 当前仅支持 Windows x64。
* 语音输入需要在应用配置中使用 ChatGPT 登录；仅使用 API Key 的 Codex 会话无法使用。

## 本地数据位置

```text
配置文件：%LOCALAPPDATA%\CodexVoiceInput\config.json
Codex 配置：%LOCALAPPDATA%\CodexVoiceInput\profiles\chatgpt
识别历史：%LOCALAPPDATA%\CodexVoiceInput\history.json
日志文件：%LOCALAPPDATA%\CodexVoiceInput\codex-voice-input.log
临时录音：%TEMP%\CodexVoiceInput
安装目录：%LOCALAPPDATA%\Programs\CodexVoiceInput
```

## 从源码构建

需要 Visual Studio 2022 或 Visual Studio Build Tools，并安装：

* .NET desktop development workload
* Windows SDK
* .NET 8 SDK

构建项目：

```powershell
.\build.ps1 -Configuration Debug
```

运行应用：

```powershell
.\run.ps1
```

运行测试：

```powershell
dotnet run --project .\tests\HotkeyContract\HotkeyContract.csproj
dotnet run --project .\tests\TextPostProcessorContract\TextPostProcessorContract.csproj
dotnet run --project .\tests\ClipboardContract\ClipboardContract.csproj
dotnet run --project .\tests\LocalizationContract\LocalizationContract.csproj
dotnet run --project .\tests\CodexProfileContract\CodexProfileContract.csproj
Get-ChildItem .\scripts\test-*-contract.ps1 | ForEach-Object { & $_.FullName }
```

构建发布包：

```powershell
.\package.ps1
```

## 常见问题

### Codex 可以用来进行 Windows 语音输入吗？

Codex Desktop 本身的语音转写能力通常存在于特定应用流程中。Codex Voice Input 将相关转写流程包装成一个 Windows 桌面工具，使其可以通过全局快捷键服务于大多数常用输入框。

### Windows 怎么使用 Codex 语音转文字？

安装 Codex CLI 和 Codex Voice Input。打开 **设置 → Codex**，点击 **“登录 Codex”** 创建独立配置。然后将光标放入输入框，按 `Ctrl+Alt+Space` 开始录音，再按一次完成录音。默认情况下文字会自动插入。

### 全局快捷键已被其他程序占用怎么办？

如果无法注册当前快捷键，Codex Voice Input 会在托盘中显示通知。请打开 **设置**，点击 **“全局快捷键”** 输入框，按下新的组合键（例如 `Ctrl+Shift+Space`），然后点击 **“保存”**。

### Codex Voice Input 支持哪些语言？

应用默认启用自动语言识别，可以处理中文、英文、日语、韩语、法语、德语、西班牙语等多种常见语言。

中英混说、技术术语、产品名称和代码相关表达也可以直接口述，不需要逐次切换语言。具体结果取决于当前转写端点和录音质量。

### 使用 Codex Voice Input 需要 OpenAI API Key 吗？

不需要。应用使用通过 Codex CLI 以 ChatGPT 账号登录的独立 Codex 配置；语音输入不使用 API Key 登录。

### Codex Voice Input 是免费的吗？

Codex Voice Input 本身采用 MIT License 开源发布。

使用转写功能需要可以访问 Codex 的 ChatGPT 账号（Plus、Pro、Business、Edu 或 Enterprise）。

### 可以在微信、浏览器和 VS Code 中使用吗？

可以在大多数普通 Windows 输入框中使用，包括常见浏览器、聊天软件、文档工具、Visual Studio Code 和多种 IDE。

部分管理员权限窗口、安全桌面、特殊终端或自定义输入控件可能阻止 `SendInput`。遇到这种情况，可以复制识别结果后手动粘贴。

### 它是一个正式的 Windows 输入法吗？

它提供接近系统级输入的使用体验，但目前不是基于 TSF 的完整 Windows 输入法，也不会出现在 Windows 输入法切换列表中。

它通过全局快捷键启动录音，并使用 Win32 输入模拟将识别结果写入当前窗口。

### 录音文件会上传到哪里？

录音会直接发送到 ChatGPT 转写端点，不会经过项目作者控制的中转服务器。

临时 WAV 会在识别完成、失败或取消后删除。

### 这是 OpenAI 官方项目吗？

不是。

Codex Voice Input 是非官方开源项目，与 OpenAI 无隶属、赞助或背书关系。

### 如果 Codex 转写接口失效怎么办？

由于项目使用的是逆向研究得到的非公开流程，接口可能随 Codex Desktop 更新而变化。

项目会根据实际情况尝试跟进新的认证格式、请求头或转写端点，但不承诺长期稳定。

## Roadmap

* 提升 Codex Desktop 更新后的接口适配效率
* 改进第二次启动时的唤醒体验
* 增加更加直观的演示 GIF
* 优化错误提示与登录失效恢复说明
* 继续降低自包含安装包体积
* 改进更多 Windows 应用中的文本输入兼容性

## 致谢

* [Wangnov/codex-asr](https://github.com/Wangnov/codex-asr)：Codex ASR 和转写流程逆向研究参考。
* [NAudio](https://github.com/naudio/NAudio)：Windows 麦克风录音支持。
* Microsoft WinUI 3 / Windows App SDK：Windows 桌面 UI 与系统集成。

## License

[MIT](LICENSE)

Third-party notices are listed in [THIRD_PARTY_NOTICES.md](THIRD_PARTY_NOTICES.md).
