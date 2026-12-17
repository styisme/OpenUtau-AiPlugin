# 安全说明

OpenUtau AI assistant 会把你的工程内容发给模型，并让模型直接改写这份工程。使用前请先了解下面几条边界。

## 报告漏洞

不要在公开 Issue 里贴漏洞细节、API Key、Token、完整工程或可复现的敏感数据。

- 安全漏洞走 GitHub Security Advisories（仓库 Security → Report a vulnerability）
- 一般问题开 Issue 前先看 [README](README.md) 的「常见问题」与 [docs/使用说明.md](docs/使用说明.md)

## 凭据处理

云端模型的 API Key 等于账号额度，按密码对待。

- 设置文件只记**环境变量名**（如 `DEEPSEEK_API_KEY`），不写明文密钥；设置窗口也不会回显密钥
- 设置文件位于 OpenUtau 数据目录 `AiPlugin\settings.json`，不入库、不随安装包分发
- 不要把 Key 写进 `.ustx`、歌词文件、项目工程的备注字段——它们会被发给模型
- 分享日志前先自查：对话记录里可能有歌词与工程结构

## 数据外发

- 插件只请求你在设置里填写的那个 Base URL，没有遥测、没有第三方上报
- 使用云端 API 时，**工程结构、音高、歌词会离开本机**；用本地 Ollama / llama.cpp / LM Studio 则不出网
- 附件（`.txt` / `.lrc` / `.srt`）随请求发送；不要附加含个人信息的文件

## 工具权限边界

- 模型通过 32 个工程工具读写当前文档，改的是**内存里的工程**，不会自动保存到磁盘
- 每次工具调用包在一个撤销组里：一次调用 = 一步 Ctrl+Z，最坏情况可以退回
- 工具层只校验参数形状，不判断语义是否正确；"降两个半音"被执行成别的意思，属于可预期风险
- 插件不读写工程以外的路径，不启动子进程（`Setup` 与模型下载除外：下载走本机 `ollama pull`）

## 命令行工具

`openutau-ai-cli` 直接读写 `.ustx` 文件，比界面更危险：

- 默认就地写回；不确定时先加 `--dry-run`，或 `--out` 写到副本
- `serve` 模式对标准输入来者不拒，**不要把它暴露到网络**，也不要在不可信输入下长期挂起
- 外部 Agent 调它时，等于把工程写权限交给那个 Agent

## 插件加载风险

- `Plugins` 目录里的 DLL 与 `.oudep` 都是托管程序集，运行时与 OpenUtau 同权限
- 装第三方插件前应当看过源码；本仓库只保证自己这两个程序集的行为
- `.oudep` 通过 `loader: DllLoader` 加载，该加载器来自上游 PR [#2679](https://github.com/openutau/OpenUtau/pull/2679)，未合并前仅在本仓库的构建里存在

## 安装包

- `Setup.exe` 由 Inno Setup 生成，**未做代码签名**，Windows SmartScreen 会提示"未知发布者"
- 安装脚本 `build/installer.iss` 全部源码在仓库里，可自行审阅或用 ISCC 重新打包
- 卸载不删除 `AiPlugin\settings.json`；如需彻底清理请手动删除

## 使用风险

- 模型可能生成不合适的歌词、误改音高、或在长对话后偏离原意；发布作品前请自己听一遍
- 本地推理占用内存与显存，超大模型可能拖慢甚至卡死系统
- 因使用本项目导致的工程损坏、账号额度消耗或合规问题由使用者自行承担

免责与归属：本项目与 OpenUtau 官方无隶属关系，OpenUtau 由其作者维护。
