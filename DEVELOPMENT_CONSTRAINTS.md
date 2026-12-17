# 开发环境约束与诚实声明

> 按 [styisme/ai-development-guidelines](https://github.com/styisme/ai-development-guidelines) 的模板填写。
> 本文档说明本仓库的实际开发条件与责任边界。未勾选的条目代表**本仓库没有条件做**，不是"忘了做"。

## 一、开发环境

- [x] 有本地 .NET 10 SDK，可本地编译（Linux 云主机）
- [x] 有 OpenUtau 源码副本，可编译插件的依赖 `OpenUtau.Core`
- [x] 可跑构建脚本（`./build.sh` 产出 `.oudep` + 独立 DLL + CLI）
- [ ] 有 Windows / macOS 真机，可本地跑 Inno Setup 与界面测试
- [x] 走标准 PR 流程（对上游 `openutau/OpenUtau` 与 `openutau/svs-index` 均以 fork + PR 提交）
- [ ] 仅靠云端 CI 编译（不适用：本地也能编译，CI 只是复核）
- [ ] 走直推 master（不适用：本仓库 `main` 由人类决定何时发版）

## 二、实际执行的机制

### 披露
- [x] 提供 [AI_DISCLOSURE.md](AI_DISCLOSURE.md)，说明 AI 参与范围与比例
- [x] README 链接披露文件与规范副本
- [x] `docs/AI-DEVELOPMENT-GUIDELINES.md` 收录上游规范（CC BY 4.0）
- [ ] Commit message 标注 `[ai-assisted]`（本项目未采用该标记，靠 PR 与披露文件追溯）

### 高危功能
- [x] 模型改动不落盘：必须人工保存（Ctrl+S），插件不会自动写文件
- [x] 每次工具调用一个撤销组，可逐步回退
- [x] 密钥只存环境变量名，不写明文
- [x] 安装包脚本全部开源，可自行重打

### 门禁
- [x] CI 编译通过才发版（`plugin` + `installer` 两个任务；tag 上双绿才挂 Release）
- [x] 发布产物有版本号与 tag，`CHANGELOG.md` 的 `[Latest]` 是唯一版本来源
- [x] 发版后同步 `svs-index` 条目的 version / url / hash

### 测试
- [ ] 真机界面测试（人类尚未在真实 OpenUtau 窗口里逐项点击五个入口）
- [x] headless 界面测试（Avalonia.Headless 复刻主窗口，验证菜单安装与幂等）
- [x] 反射层验证（`Assembly.LoadFile` + `GetExportedTypes` 得到 5 个 `BatchEdit`）
- [x] CLI 冒烟（`new → add_part → add_notes → notes`）

## 三、诚实声明

- 本仓库的**界面行为**只经过 headless 验证与反射验证：AI 菜单出现在 `File | Tools | AI | Help` 这一结果是在复刻的窗口上得到的，**尚未由人类在真实 OpenUtau 里肉眼确认**。
- CI 编译通过只代表语法、依赖与打包流程正确，**不代表功能在目标机器上可用**。
- 安装包在 windows-latest 上编译成功，**未在真实 Windows 上双击运行过**。
- 云端 API 与本地 Ollama 的完整对话链路由使用者自行在真实环境验证；本仓库未做过端到端模型调用测试。

## 四、敏感模块清单

| 模块 | 验证状态 |
|---|---|
| `src/OpenUtau.AiPlugin/Views/AiMainMenu.cs`（视觉树插入菜单） | ⚠️ 仅 headless |
| `src/OpenUtau.AiPlugin/BatchEdits.cs`（传统入口可发现性） | ✅ 反射验证 + CI |
| `src/OpenUtau.AiPlugin/Views/AiProjectHost.cs`（撤销组 + 文档命令） | ⚠️ 仅 headless（未在真机连续编辑） |
| `src/OpenUtau.AiPlugin/AiClient.cs`（模型客户端与密钥读取） | ⚠️ 仅接口层验证，未跑通全链路 |
| `src/OpenUtau.AiPlugin.Cli/`（直接写 `.ustx`） | ✅ 本地冒烟 |
| `build/installer.iss`（写 `Plugins` 目录、判断进程） | ⚠️ 仅 CI 编译 |
| `.github/workflows/build.yml`（发布与产物） | ✅ CI |

> 标注 `⚠️` 的模块不代表不能发布，但使用前请评估风险。

## 五、我们承认这不完美

逐行人工审阅、真机回归、代码签名，这些在本仓库里**部分缺位**。

我们用「**披露 + 门禁（能做的部分）+ 默认不自动保存**」承担了**实质责任**，而不是假装做到了所有**形式责任**。

这是约束下的选择，不是对标准的否定。
