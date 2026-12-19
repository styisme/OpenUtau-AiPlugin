<img src="/icon.svg" alt="icon" width="120" />

# OpenUtau AI assistant

> 让模型直接改你的工程 —— OpenUtau AI 助手插件

[![Version](https://img.shields.io/badge/version-1.4.0-blue.svg)](CHANGELOG.md)
[![CI](https://github.com/styisme/OpenUtau-AiPlugin/actions/workflows/build.yml/badge.svg)](https://github.com/styisme/OpenUtau-AiPlugin/actions/workflows/build.yml)
[![Platform](https://img.shields.io/badge/platform-Windows%20%7C%20macOS%20%7C%20Linux-lightgrey.svg)](#系统要求)
[![OpenUtau](https://img.shields.io/badge/OpenUtau-.NET%2010%20%E7%89%88-green.svg)](#系统要求)
[![License](https://img.shields.io/badge/license-MIT-orange.svg)](#许可证)
[![AI disclosure](https://img.shields.io/badge/AI-95%25%20%E7%94%9F%E6%88%90-blueviolet.svg)](AI_DISCLOSURE.md)

一个 OpenUtau 插件：主窗口多一个 **AI** 菜单，让本地或云端的大模型读你的工程、改你的工程，也能写 LRC/SRT 草稿、填词、改写歌词。

它不是一个给编辑器打的补丁，而是一个普通插件。装上它，界面多一个菜单；删掉它，OpenUtau 和原来一模一样。

每一次工具调用都走 OpenUtau 自己的文档命令，所以 **一次 AI 编辑 = 一步 Ctrl+Z**。

---

## ✨ 特性

- **自由对话改工程** — 说"把第二轨整体升高一个半音""这一句歌词改成三音节"，模型直接调用工程工具完成
- **32 个工程工具** — 音符 / 片段 / 轨道 / 工程四层，读与写都在内，模型看到的是真实的 USTX 结构
- **一步撤销** — 每次工具调用包在一个撤销组里，不会把整段操作糊成十几步
- **本地与云端共存** — Ollama、llama.cpp、LM Studio、DeepSeek、Qwen、OpenAI、Moonshot、智谱、OpenRouter 同时配置，随时切换默认模型
- **按内存推荐模型** — 读到本机内存后给出"能跑"的模型清单（小到 Qwen2.5-0.5B，大到 DeepSeek-R1 级别），设置窗口里可直接下载
- **LRC/SRT 草稿** — 按音高、时长、断句生成带时间戳的歌词草稿，交给编辑器保存
- **填入歌词** — LRC / SRT / 纯文本 / 内置歌词，一次贴到选中片段的所有音符上
- **改写歌词** — 换语言、换主题，保持音节数，不动旋律
- **两种安装方式** — `.oudep` 包（需要带插件加载器的构建）与传统 DLL（**当前发行版就能用**）
- **命令行工具** — `openutau-ai-cli`，让外部 Agent 像内置助手一样改工程，还能批量、干跑、一次导出

---

## 📋 系统要求

|项目|要求|
|-|-|
|OpenUtau 版本|**.NET 10 版本**（0.1.5xx 及以后的官方构建）|
|操作系统|Windows 10 / 11、macOS、Linux|
|.NET 运行时|.NET 10（官方 OpenUtau 已自带，插件不自带运行时）|
|模型|任意 OpenAI 兼容接口；本地推理需自行安装 Ollama / llama.cpp / LM Studio|
|网络|仅在使用云端 API 时需要|

⚠️ 插件编译目标是 `net10.0`。.NET 8 时代的旧版 OpenUtau 无法加载它，请先升级 OpenUtau。

💡 插件**不打包任何模型**。本地模型由你安装的推理程序提供，插件只通过 `http://localhost:.../v1` 与它对话。

---

## 📦 安装

### 方式一：安装包（Windows，推荐）

1. 从 [Releases](https://github.com/styisme/OpenUtau-AiPlugin/releases) 下载 `OpenUtauAiPlugin-vX.Y.Z-Setup.exe`
2. **完全关闭 OpenUtau**（任务管理器确认没有 `OpenUtau.exe`）
3. 双击安装包，按提示下一步
4. 安装程序会自己找 OpenUtau 的 `Plugins` 目录，找不到就手动选
5. 完成后可以勾选启动 OpenUtau

### 方式二：`.oudep` 包（需要支持插件入口点的构建）

1. 下载 `openutau-ai-X.Y.Z.oudep`
2. OpenUtau → **工具 → 包管理器** → 安装 → 选中该文件
3. 重启，钢琴卷帘的**批量编辑**菜单里出现 `AI: …` 各项

包清单里声明的就是 OpenUtau 自己的包机制：

```yaml
entrypoints:
  - loader: PluginDll
    path: OpenUtau.AiPlugin.dll
```

即 [`openutau/OpenUtau#2679`](https://github.com/openutau/OpenUtau/pull/2679) 引入的 `PluginDll` 加载器——包里的 DLL 走的是 `Data/Plugins` 那条完全相同的加载路径。没有该加载器的构建会在日志里写"未知加载器"，包照装但不生效，请改用方式一或三。

### 方式三：传统插件（当前所有发行版都能用）

只放一个 DLL：

|平台|目录|
|-|-|
|Windows（安装版）|`文档\OpenUtau\Plugins`|
|Windows（便携版）|`OpenUtau.exe` 同级的 `Plugins`|
|macOS|`~/Library/OpenUtau/Plugins`|
|Linux|`~/.local/share/OpenUtau/Plugins`（或 `$XDG_DATA_HOME/OpenUtau/Plugins`）|

1. 把 `OpenUtau.AiPlugin.dll` 复制进去
2. 重启 OpenUtau
3. 主窗口菜单栏出现 **AI**（在"帮助"前面）；钢琴卷帘的 **Notes** 菜单里也有同样五项

原理：`Plugins` 目录里的 DLL 会被扫描 `BatchEdit` 实现，这是 OpenUtau 多年的老机制。这五个 `BatchEdit` 只是启动器——点开窗口就返回，钢琴卷帘不会卡在模型请求上。

💡 `Plugins` 目录里的 DLL 会被 OpenUtau **锁定**，升级前务必完全退出。

---

## 🎤 使用方法

### 1. 先配模型

**AI → AI settings**（第一次点任何 AI 菜单项时也会自动弹出）：

- **本地**：先启动 Ollama / llama.cpp server / LM Studio，填 `http://localhost:11434/v1` 之类的地址
- **云端**：填 Base URL，把 API Key 放进环境变量（设置里只记变量名，不存明文密钥）
- **默认模型**：在列表里选一个，之后所有窗口都用它

### 2. 五种入口

|入口|作用|
|-|-|
|Free chat...|自由对话，模型可读写当前工程|
|Draft LRC/SRT...|给选中片段生成带时间戳的歌词草稿|
|Fill lyrics...|把 LRC / SRT / TXT 贴到音符上|
|Rewrite lyrics...|改写歌词，保持音节数|
|AI settings...|模型与提供商设置|

### 3. 对话里能做什么

```text
把第 2 轨所有音符降两个半音
第 3 片段第 5 到 12 个音符歌词改成 "la"
这个工程 BPM 是多少？第一段有几个音？
把这段旋律的歌词写成日语版本，音节数不要变
```

模型会调用工具、看到执行结果，再接着说。改动立刻出现在编辑器里；不满意就 Ctrl+Z，一次撤销一步。

### 4. 深度思考与联网搜索

对话窗口顶部有两个开关：

- **深度思考** — 所选模型支持推理时开启，回答前先想
- **联网搜索** — 需要提供商支持；纯本地模型一般关掉

### 5. 附件

对话窗口可以附加 `.txt` / `.lrc` / `.srt` 文件，让模型按文件内容填词或改写。

---

## 🖥️ 命令行工具

`openutau-ai-cli` 用同一套工具直接改 `.ustx`，适合外部 Agent 或脚本：

```bash
openutau-ai-cli info song.ustx                 # 工程概览
openutau-ai-cli notes song.ustx --part 0       # 列出音符
openutau-ai-cli apply-lyrics song.ustx --part 0 --file lyrics.lrc
openutau-ai-cli call song.ustx --tool add_note --args '{"part":0,"pitch":"C4"}'
openutau-ai-cli batch song.ustx --file script.json --dry-run
openutau-ai-cli serve song.ustx                # 一行一个 JSON 请求的常驻会话
```

比界面多出来的能力：批量执行只保存一次、`--dry-run` 不落盘试跑、`import-lyrics` 一次灌进所有片段、`tools` 把工具定义直接打成 JSON 给模型看。

---

## ⚙️ 配置

设置写在 OpenUtau 数据目录下：

```text
<数据目录>\AiPlugin\settings.json

Windows 安装版：文档\OpenUtau\AiPlugin\settings.json
Windows 便携版：OpenUtau.exe 同级 \AiPlugin\settings.json
macOS：        ~/Library/OpenUtau/AiPlugin/settings.json
Linux：        ~/.local/share/OpenUtau/AiPlugin/settings.json
```

结构（节选）：

```json
{
  "providers": [
    { "name": "ollama", "baseUrl": "http://localhost:11434/v1", "apiKeyEnv": "" },
    { "name": "deepseek", "baseUrl": "https://api.deepseek.com/v1", "apiKeyEnv": "DEEPSEEK_API_KEY" }
  ],
  "model": "qwen2.5:7b",
  "deepThinking": false,
  "webSearch": false
}
```

密钥只以**环境变量名**出现，文件里没有明文。删掉这个文件等于恢复默认设置。

---

## 🤖 AI 与透明度

本项目按 [styisme/ai-development-guidelines](https://github.com/styisme/ai-development-guidelines)（v1.0.0，CC BY 4.0）执行：**人类负责需求、审阅、验收与发布决策，AI 负责生成，生成内容必须可验证、可披露。**

- [AI_DISCLOSURE.md](AI_DISCLOSURE.md) — AI 参与范围、人类工作、验证状态与已知风险（约 95% 代码由 AI 生成）
- [docs/AI-DEVELOPMENT-GUIDELINES.md](docs/AI-DEVELOPMENT-GUIDELINES.md) — 完整规范中译副本（上游 CC BY 4.0）
- [DEVELOPMENT_CONSTRAINTS.md](DEVELOPMENT_CONSTRAINTS.md) — 本仓库的真实开发条件：哪些验证做了、哪些没条件做
- [SECURITY.md](SECURITY.md) — 密钥处理、数据外发、工具权限与安装包风险

一句话总结验证边界：菜单安装与批处理可发现性经过 headless 与反射验证，CLI 做过冒烟；**真实 GUI 里的逐项点击尚未由人类完成**，细节见开发约束说明。

---

## 🐛 常见问题

<details>
<summary><b>Q1：菜单里没有 AI？</b></summary>

- 确认 DLL 位置正确，且文件名就是 `OpenUtau.AiPlugin.dll`
- 确认放的是 `OpenUtau.AiPlugin.dll` 本身，不是解压出来的子目录
- 帮助 → 显示日志，搜索 `AI menu` 或 `Could not add the AI menu`
- 完全退出后重启 OpenUtau

</details>

<details>
<summary><b>Q2：点了菜单没反应？</b></summary>

- 没配模型时，第一次点击会先弹设置窗口，这是预期行为
- 没有打开工程时，会提示"Open a project first"
- 看日志里有没有 `AI window failed`

</details>

<details>
<summary><b>Q3：本地模型连不上？</b></summary>

- Ollama 需要先 `ollama serve`（或打开 Ollama 应用），地址 `http://localhost:11434/v1`
- llama.cpp server：`http://localhost:8080/v1`
- 用浏览器或 `curl http://localhost:11434/v1/models` 确认接口活着
- 设置里点"下载推荐模型"会调用 `ollama pull`；提示找不到 ollama 说明它不在 PATH 里

</details>

<details>
<summary><b>Q4：模型改了工程，界面没变？</b></summary>

改动走的是文档命令，正常会立刻刷新。若没有：

- 看对话窗口里那条工具调用是成功还是报错
- 撤销一步（Ctrl+Z）确认是否真的写入

</details>

<details>
<summary><b>Q5：撤销怎么回退了那么多？</b></summary>

每次工具调用是一个撤销组，**一次调用 = 一步**。模型连调五个工具，就是五步。想退回更远就多按几次，想只退一半就少按几次。

</details>

<details>
<summary><b>Q6：同时装了 `.oudep` 和 DLL，会重复吗？</b></summary>

不会。检测到构建自带 Plugins 菜单时，DLL 那套不再往主窗口加第二个 AI 菜单，只保留钢琴卷帘里的入口。

</details>

<details>
<summary><b>Q7：DLL 复制进去就消失了？</b></summary>

OpenUtau 正在运行，文件被锁定，复制失败或被清理。完全退出后重试，并确认没有和官方内置插件同名的文件冲突。

</details>

---

## 📝 版本历史

完整变更记录见 [CHANGELOG.md](CHANGELOG.md)。简表：

|版本|主要改动|
|-|-|
|**v1.4.0**|`.oudep` 改用 `PluginDll` 入口点，与 OpenUtau 的包机制对齐|
|**v1.3.0**|提供 Inno Setup 安装包；README / CHANGELOG / CONTRIBUTING / 使用说明统一为固定格式|
|v1.2.0|传统 DLL 也拥有主窗口 AI 菜单；未打开工程时给出提示|
|v1.1.0|拆成核心 + 宿主两层，传统 DLL 正式可用|
|v1.0.0|首版：`.oudep` 包 + Plugins 菜单|

> 版本号自 v1.0.0 起严格遵循 [SemVer 2.0.0](https://semver.org/lang/zh-CN/)。

---

## 📂 仓库结构

```text
OpenUtau-AiPlugin/
├── README.md / CHANGELOG.md / CONTRIBUTING.md / LICENSE
├── AI_DISCLOSURE.md                       # AI 生成声明
├── DEVELOPMENT_CONSTRAINTS.md             # 开发环境约束与诚实声明
├── SECURITY.md                            # 安全说明
├── icon.svg / icon.ico                     # 图标
├── build.sh                                # 构建 + 打 .oudep + 输出独立 DLL
├── build/
│   ├── installer.iss                       # Inno Setup 安装脚本
│   └── wizard-large.bmp / wizard-small.bmp  # 安装向导图片
├── package/
│   ├── oudep.yaml                          # 包元数据（id / version / entrypoint）
│   └── README.txt                          # 装进包里的说明
├── src/OpenUtau.AiPlugin/                  # 核心：不引用主程序，传统 DLL 就是它
│   ├── AiAgent.cs / AiClient.cs / AiCatalog.cs / AiHardware.cs
│   ├── AiPrompts.cs / AiTypes.cs / AiStrings.cs / AiSettingsStore.cs
│   ├── AiActions.cs / BatchEdits.cs
│   └── Views/                              # 对话窗、设置窗、主窗口菜单、工程宿主
├── src/OpenUtau.AiPlugin.Cli/              # openutau-ai-cli
├── docs/
│   ├── 使用说明.md                          # 安装与使用教程
│   └── AI-DEVELOPMENT-GUIDELINES.md        # AI 开发规范中译副本（CC BY 4.0）
└── .github/
    ├── workflows/build.yml                 # CI：构建 .oudep / CLI / 安装包
    └── pull_request_template.md            # PR 自查清单
```

历史产物不入库，由 [GitHub Releases](https://github.com/styisme/OpenUtau-AiPlugin/releases) 分发。

---

## 🔨 从源码编译

需要 .NET 10 SDK，以及一份 OpenUtau 源码（插件要引用它的 `OpenUtau.Core`）。

```bash
# 默认认为 OpenUtau 源码在 ../openutau-pr，也可用环境变量指定
export OPENUTAU_ROOT=/path/to/OpenUtau
./build.sh
```

产物：

- `dist/openutau-ai-X.Y.Z.oudep` — 包管理器用的压缩包
- `dist/OpenUtau.AiPlugin.dll` — 传统安装用的单文件

### 打包安装程序

需要 [Inno Setup 6](https://jrsoftware.org/isdl.php)（Windows）：

```powershell
& "${env:ProgramFiles(x86)}\Inno Setup 6\ISCC.exe" build\installer.iss
```

输出在 `build\dist\`。版本号默认从 `dist\OpenUtau.AiPlugin.dll` 的文件版本读取，也可用 `/DMyAppVersion=X.Y.Z` 覆盖。

开发流程、提交规范与发版步骤见 [CONTRIBUTING.md](CONTRIBUTING.md)。

---

## 🙏 致谢

- [OpenUtau](https://github.com/openutau/OpenUtau) — 开源歌声合成软件，也是本插件的宿主
- [openutau-cn-to-ja](https://github.com/styisme/openutau-cn-to-ja) — 安装脚本与文档格式的来源
- [Ollama](https://ollama.com)、[llama.cpp](https://github.com/ggml-org/llama.cpp)、[LM Studio](https://lmstudio.ai) — 本地推理
- 所有测试与反馈的用户

---

## 📄 许可证

本项目使用 [MIT License](LICENSE)。

---

祝调教愉快，也祝模型听话。🎹
