# AI 生成声明

本项目（OpenUtau AI assistant）在开发、重构与文档整理过程中使用了大型语言模型辅助生成。

**核心声明：约 95% 的代码与文档由 AI 直接输出；人类开发者负责需求定义、方向决策、审阅、验收与发布。**

最后更新：2026-12-17

执行规范：[styisme/ai-development-guidelines](https://github.com/styisme/ai-development-guidelines) v1.0.0（CC BY 4.0），本地副本见 [docs/AI-DEVELOPMENT-GUIDELINES.md](docs/AI-DEVELOPMENT-GUIDELINES.md)。开发条件与验证边界见 [DEVELOPMENT_CONSTRAINTS.md](DEVELOPMENT_CONSTRAINTS.md)。

## AI 参与的部分

- `src/OpenUtau.AiPlugin/`（核心程序集）：模型客户端（OpenAI 兼容，覆盖 Ollama / llama.cpp / LM Studio / DeepSeek / Qwen / OpenAI / Moonshot / 智谱 / OpenRouter）、32 个工程工具、按内存推荐模型的目录、对话窗与设置窗、`AiProjectHost`（一次工具调用一个撤销组）、`BatchEdits`（传统入口）、`AiMainMenu`（视觉树安装主窗口菜单）——均由 AI 生成
- `src/OpenUtau.AiPlugin.Host/`（宿主程序集）：`IAppPlugin` 实现，把五项挂到 Plugins 菜单，由 AI 生成
- `src/OpenUtau.AiPlugin.Cli/`：`openutau-ai-cli`，读 / 写 / 批量 / 干跑 / 常驻会话，由 AI 生成
- 上游 PR [openutau/OpenUtau#2679](https://github.com/openutau/OpenUtau/pull/2679)：`OpenUtau/Plugins/DllLoader.cs`、`AppPlugins.cs`、主窗口 `PluginsMenu`、`PluginsMenuTest.cs`，由 AI 在 fork 中生成
- `build.sh`、`package/oudep.yaml`、`package/README.txt`、`build/installer.iss`、`.github/workflows/build.yml`：构建、打包与安装脚本，由 AI 生成
- `icon.svg` / `icon.ico` / `build/wizard-*.bmp`：由 AI 用脚本绘制
- 全部文档：README、CHANGELOG、CONTRIBUTING、`docs/使用说明.md`、本声明与安全说明，由 AI 起草

## 人类负责的工作

- 定义产品方向：要"把 AI 融进 OpenUtau"、要 API + 本地模型、要 CLI；在 #2677 被维护者以"应做成插件或 fork"关闭后，决定"做成插件"而不是继续争
- 决定技术路线：先加上游插件加载器（#2679），再把 AI 拆成独立仓库；在插件加载器尚未合并时，指定走"传统插件法"让功能今天就能用
- 界定权限与边界：AI 助手可以读写工程、CLI 可以改文件；确认失败要降级而不是崩溃
- 决定版本节奏与对外口径：1.0.0 → 1.1.0 → 1.2.0 → 1.3.0 各发一次，PR / Release 文案由人工过目
- 指定文档格式：要求按 `openutau-cn-to-ja` 的 README / CHANGELOG / CONTRIBUTING / 安装脚本格式对齐，并要求补 AI 声明与安全说明
- 保留审计与回滚权：所有改动在 Git 历史与 GitHub PR 中可追溯，可随时回退或删除仓库

## 自动化边界

- CI（`.github/workflows/build.yml`）在每次 push / PR / tag 上自动构建 `.oudep`、CLI，并在 windows-latest 上用 Inno Setup 打出 `Setup.exe`
- 没有自动合并、没有自动发版：合并与发布由人类在 GitHub 上操作
- 没有遥测，不上传仓库或用户数据；插件只请求用户在设置里配置的模型端点

## 验证状态

- **已通过**：GitHub Actions `plugin` 任务（Linux：`./build.sh` 产出 `.oudep` 与独立 DLL、编译 CLI）与 `installer` 任务（Windows：Inno Setup 打包 `Setup.exe`），tag `v1.3.0` 上双双 success
- **已本地验证**：
  - 传统插件可发现性 —— 按 `DocManager.SearchAllPlugins` 的真实规则 `Assembly.LoadFile` + `GetExportedTypes`，得到 5 个可实例化的 `BatchEdit`，且程序集引用列表里没有 `OpenUtau`
  - 主窗口菜单 —— headless Avalonia 复刻主窗口 + 菜单，调用真实安装逻辑后得到 `File | Tools | AI | Help`、AI 下 6 项、二次调用不重复；带 `PluginsMenu` 的宿主构建上正确跳过
  - CLI —— `new → add_part → add_notes → notes` 冒烟通过，输出 tick / ms / pitch / lyric 正确
- **未完成（人类待做）**：在真实 OpenUtau 窗口里逐项点击五个入口；macOS 与 Linux 桌面的菜单插入未实测；云端 API 与本地 Ollama 的完整对话链路需要在真实环境跑一轮
- **未覆盖**：.NET 8 时代的旧版 OpenUtau、ARM64 Windows、超大工程（数万音符）下的性能与撤销表现

## 已知局限与风险

1. 主窗口菜单靠 Avalonia 视觉树插入，前提是主窗口仍有一个 `Menu`。OpenUtau 若改版换掉菜单栏，该功能会静默降级为"只有钢琴卷帘入口"，日志里会有 `Could not add the AI menu`
2. 模型输出不可信：工具层只校验参数形状，不做语义正确性判断（例如"降两个半音"可能被理解成"降两个音"）。所有改动都走文档命令，靠**一步撤销**兜底，不做沙箱隔离
3. 工程内容（含歌词）会随请求发送到你配置的模型端点。用云端 API 时等于把歌词交给第三方；纯离线场景请只配置本地推理程序
4. 插件与 OpenUtau 同权限运行：`.oudep` 与 `Plugins` 里的 DLL 都是托管程序集，安装第三方包前应当看过源码
5. `Setup.exe` 未做代码签名，Windows SmartScreen 会提示"未知发布者"
6. AI 整理的菜单文案、工具描述与文档可能仍有偏差；对外承诺以源码行为为准

## 协议

- 本仓库代码（`src/`、`build.sh`、`build/installer.iss`、workflows）：MIT，见 [LICENSE](LICENSE)
- `docs/AI-DEVELOPMENT-GUIDELINES.md`：上游 CC BY 4.0 中译副本，保留出处
- 安装向导图片与图标为项目自有素材，可随本项目一起分发

本声明不替代安全说明，敏感行为与凭据处理见 [SECURITY.md](SECURITY.md)。
