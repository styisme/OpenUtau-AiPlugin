## 这个 PR 做了什么

<!-- 一句话说明目的；关联 Issue 用 #123 -->

## 自查清单

- [ ] 已说明 AI 参与程度（哪些文件由 AI 生成、哪些经过人工修改）
- [ ] 已在本地完成编译（`./build.sh`，或 `dotnet build src/<项目> -p:OpenUtauRoot=<绝对路径>`）
- [ ] 传统插件仍可被官方发行版发现（`Assembly.LoadFile` + `GetExportedTypes` 得 5 个 `BatchEdit`，且引用里没有 `OpenUtau`）
- [ ] 界面改动已在真实 OpenUtau 里看过（没看过请在此说明原因，并在 [DEVELOPMENT_CONSTRAINTS.md](../DEVELOPMENT_CONSTRAINTS.md) 更新验证状态）
- [ ] 安全敏感代码已人工逐行审阅（`AiClient.cs` 的密钥与请求、`AiMainMenu.cs` 的视觉树操作、`Cli/` 的文件写入、`workflows` 权限）
- [ ] 文档已同步（`README` / `CHANGELOG` / `docs/使用说明.md` 按影响面更新）
- [ ] 若公共行为有变，`AI_DISCLOSURE.md` 的「验证状态 / 已知局限」已更新
- [ ] 未提交任何 API Key、`settings.json`、模型文件或用户工程

## 验证记录

<!-- 命令、退出码、截图或日志摘要；敏感字段先脱敏 -->
