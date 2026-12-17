# 贡献指南

感谢参与 OpenUtau AI assistant 的开发！本项目采用轻量但明确的源代码管理规范：Conventional Commits + SemVer 2.0.0 + CHANGELOG，CI 全自动验证。

本项目按 [styisme/ai-development-guidelines](https://github.com/styisme/ai-development-guidelines) v1.0.0 执行 AI 协作规范（副本见 [docs/AI-DEVELOPMENT-GUIDELINES.md](docs/AI-DEVELOPMENT-GUIDELINES.md)）。提 PR 前请读完：

- [AI_DISCLOSURE.md](AI_DISCLOSURE.md) — 哪些是 AI 生成的、哪些验证过
- [DEVELOPMENT_CONSTRAINTS.md](DEVELOPMENT_CONSTRAINTS.md) — 本仓库能做什么验证、不能做什么
- [SECURITY.md](SECURITY.md) — 密钥、数据外发与工具权限的边界

## 本地开发

需要 .NET 10 SDK，以及一份 OpenUtau 源码（插件引用它的 `OpenUtau.Core`）。

```bash
# 1. 指定 OpenUtau 源码位置（默认 ../openutau-pr）
export OPENUTAU_ROOT=/path/to/OpenUtau

# 2. 构建并打包（.oudep + 传统安装用的单文件 DLL）
./build.sh

# 3. 单独编译某一层
dotnet build src/OpenUtau.AiPlugin -p:OpenUtauRoot="$OPENUTAU_ROOT"
dotnet build src/OpenUtau.AiPlugin.Host -p:OpenUtauRoot="$OPENUTAU_ROOT"
dotnet build src/OpenUtau.AiPlugin.Cli  -p:OpenUtauRoot="$OPENUTAU_ROOT"

# 4. 打包安装程序（Windows，需要 Inno Setup 6）
& "${env:ProgramFiles(x86)}\Inno Setup 6\ISCC.exe" build\installer.iss
```

`-p:OpenUtauRoot` 必须是**绝对路径**，相对路径会按插件工程目录解析而失败。

## 目录结构

| 目录 | 职责 |
|---|---|
| `src/OpenUtau.AiPlugin/` | 核心程序集：模型客户端、工具、窗口、主窗口菜单、传统 `BatchEdit` 入口。**不引用主程序**，因此能在官方发行版加载 |
| `src/OpenUtau.AiPlugin.Host/` | 宿主程序集：实现 `IAppPlugin`，只负责把五项挂到 Plugins 菜单 |
| `src/OpenUtau.AiPlugin.Cli/` | 命令行工具 `openutau-ai-cli`，只依赖 `OpenUtau.Core` |
| `package/` | `.oudep` 元数据与包内说明 |
| `build/` | Inno Setup 脚本与安装向导图片 |
| `docs/` | Markdown 文档 |
| `dist/` | 构建产物（已 gitignore，不入库） |

## 提交信息规范（Conventional Commits）

提交信息必须符合 [Conventional Commits](https://www.conventionalcommits.org/zh-hans/)：

```
<type>(<scope>): <描述>

[可选正文]
```

常用 type：

| type | 用途 | 示例 |
|---|---|---|
| `feat` | 新功能（用户可见） | `feat: 主窗口增加 AI 菜单` |
| `fix` | 缺陷修复 | `fix: 未打开工程时提示而不是静默返回` |
| `docs` | 文档 | `docs: 统一 README 格式` |
| `refactor` | 重构（不改行为） | `refactor: 抽离 AiProjectHost` |
| `test` | 测试 | `test: 补充传统插件可发现性校验` |
| `ci` | CI/CD | `ci: 流水线加入安装包构建` |
| `build` | 构建脚本 | `build: build.sh 输出独立 DLL` |
| `perf` | 性能 | `perf: 复用 HttpClient` |
| `chore` | 杂项 | `chore: 更新 .gitignore` |

规则：

- 描述用中文即可，首字母不加句号
- 破坏性变更必须带 `!`（如 `feat!:`）并在正文写明影响
- `feat`/`fix`/`perf` 会成为 CHANGELOG 的素材；`chore`/`refactor` 等通常不记录

## 语义化版本（SemVer 2.0.0）

版本格式 `MAJOR.MINOR.PATCH`：

| 递增 | 何时 | 本项目示例 |
|---|---|---|
| **MAJOR** | 不兼容的公共行为变更 | 改 `.oudep` 的 `id`、删菜单项、提高 OpenUtau/.NET 最低版本要求 |
| **MINOR** | 向后兼容的新功能 | 新增菜单项、新增工具、新增安装方式 |
| **PATCH** | 向后兼容的修复 | 修菜单不出现、修窗口崩溃 |

预发布：`1.3.0-beta.1`；Git tag：`v1.3.0`。

本项目的「公共行为」指以下内容，改动时按上表判断版本递增：

- `.oudep` 的 `id`、入口点与程序集名
- 主窗口 / 钢琴卷帘菜单项及其文案
- 工具名称与参数（模型和 CLI 都依赖它们）
- 设置文件位置 `Data/AiPlugin/settings.json` 及其字段
- 支持的 OpenUtau / .NET 版本要求
- 支持的安装方式与 DLL 路径

## 发版检查单

1. **更新版本号**（三处 + 文档）：
   - `package/oudep.yaml` — `version:`（`build.sh` 从这里读版本并命名产物）
   - `src/OpenUtau.AiPlugin/OpenUtau.AiPlugin.csproj` — `<Version>`（安装包用它的文件版本作默认值）
   - `src/OpenUtau.AiPlugin.Host/OpenUtau.AiPlugin.Host.csproj` — `<Version>`
   - `README.md` — 版本徽章与版本历史表
2. **更新 CHANGELOG.md**：新条目用 `## [Latest] X.Y.Z`，旧条目去掉 `[Latest]`
3. **构建**：`./build.sh`，确认 `dist/` 里 `.oudep` 与独立 DLL 都在
4. **提交**：`release: vX.Y.Z - 摘要`
5. **打 tag 并推送**：`git tag vX.Y.Z && git push origin vX.Y.Z`
6. **创建 GitHub Release**，附上 `.oudep`、`OpenUtau.AiPlugin.dll`，以及 CI 产出的 `Setup.exe`
7. 若已收录到 [svs-index](https://github.com/openutau/svs-index)，同步更新条目里的 `version` / `url` / `hash`

## PR / 推送流程

- 模板见 [.github/pull_request_template.md](.github/pull_request_template.md)，自查清单七项
- 直接推送 `main` 或发起 PR 均可，但 **CI（构建 + 打包）必须通过**
- 改动核心程序集后，至少本地验证一次「传统插件可被发现」：`Assembly.LoadFile` + `GetExportedTypes` 应能拿到 5 个 `BatchEdit`，且程序集引用里**没有** `OpenUtau`
- 界面改动请在 Windows 或 Linux 上实际启动 OpenUtau 看一眼，headless 验证不等于肉眼确认
- 公共行为有变（菜单项、工具名、设置文件字段、安装路径、最低版本）时，**必须**同步更新 [AI_DISCLOSURE.md](AI_DISCLOSURE.md) 的「验证状态 / 已知局限」与 [DEVELOPMENT_CONSTRAINTS.md](DEVELOPMENT_CONSTRAINTS.md) 的敏感模块表
