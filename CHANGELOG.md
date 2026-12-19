# Changelog

本项目的重要变更都记录在此文件。

格式基于 [Keep a Changelog](https://keepachangelog.com/zh-CN/1.0.0/)，
版本号遵循 [Semantic Versioning 2.0.0](https://semver.org/lang/zh-CN/)。

> **`## [Latest] X.Y.Z`**：CI 构建安装包时读取的唯一版本来源。
>   发新版时把 `[Latest]` 头衔移到新条目上，旧条目改为 `## X.Y.Z`。
>   两个 `[Latest]` 同时存在时，CI 只取文件中靠上的那一个。

## [Unreleased]

## [Latest] 1.4.0

### Changed

- `.oudep` 的入口点改为 `loader: PluginDll`，与 OpenUtau 的包机制对齐（上游 PR #2679）：包里的 DLL 走 `Data/Plugins` 那条相同的加载路径，装好即出现在钢琴卷帘的**批量编辑**菜单，不再依赖单独的 `Plugins` 菜单。旧构建会写"未知加载器"，包照装但不生效

### Added

- `AI_DISCLOSURE.md`：AI 参与范围、人类工作、自动化边界、验证状态与已知风险
- `docs/AI-DEVELOPMENT-GUIDELINES.md`：上游 ai-development-guidelines v1.0.0 中译副本（CC BY 4.0）
- `DEVELOPMENT_CONSTRAINTS.md`：开发环境勾选清单、诚实声明与敏感模块验证状态表
- `SECURITY.md`：密钥处理、数据外发、工具权限、安装包与插件加载风险
- `.github/pull_request_template.md`：七项自查（AI 参与程度 / 编译 / 传统插件可发现性 / 真机确认 / 敏感代码审阅 / 文档同步 / 无密钥入库）
- README 增加「AI 与透明度」章节与徽章

## 1.3.0

### Added

- Inno Setup 安装脚本（`build/installer.iss`）：自动探测 OpenUtau 的 `Plugins` 目录（安装版 / 便携版 / 各平台布局），安装前检查 OpenUtau 是否在运行，安装后可勾选启动 OpenUtau 与查看说明
- CI 新增 `installer` 任务（windows-latest）：安装 Inno Setup、按 CHANGELOG 版本号打包 `OpenUtauAiPlugin-vX.Y.Z-Setup.exe`
- 项目图标 `icon.svg` / `icon.ico`，以及安装向导图片
- `CHANGELOG.md`、`CONTRIBUTING.md`、`docs/使用说明.md`，与其它仓库保持同一套文档格式

### Changed

- README 重写为中文统一格式：徽章、特性、系统要求、三种安装方式、使用方法、配置、常见问题、版本历史、仓库结构、从源码编译

## 1.2.0

### Added

- 传统安装（`Plugins` 目录里的 DLL）也会在主窗口菜单栏添加 **AI** 菜单，位置在"帮助"之前
- 未打开工程时点击 AI 菜单项会提示"Open a project first"，而不是静默无反应

### Changed

- 主窗口菜单通过 Avalonia 视觉树添加，不反射任何主程序类型；加载时机用模块初始化器 + 调度器重试 + 批处理构造三处兜底
- 检测到构建自带 Plugins 菜单时跳过视觉树菜单，避免同一功能出现两份

## 1.1.0

### Added

- 拆为核心程序集（只引用 `OpenUtau.Core` 与 Avalonia）与宿主程序集（引用主程序），核心程序集因此能在没有 `IAppPlugin` 的官方发行版里加载
- 五个 `BatchEdit` 启动器：`AI: Ask the assistant...` / `AI: Draft LRC/SRT...` / `AI: Fill lyrics...` / `AI: Rewrite lyrics...` / `AI: Settings...`
- Release 同时提供 `.oudep` 与单文件 `OpenUtau.AiPlugin.dll`

## 1.0.0

### Added

- 首版：`.oudep` 包，安装后主窗口多出 Plugins 菜单
- 自由对话（32 个工程工具）、LRC/SRT 草稿、填入歌词、改写歌词、模型设置
- 本地与云端提供商共存：Ollama、llama.cpp、LM Studio、DeepSeek、Qwen、OpenAI、Moonshot、智谱、OpenRouter
- 按本机内存推荐可运行模型，并支持在设置窗口里下载
- `openutau-ai-cli` 命令行工具，供外部 Agent 直接改工程
