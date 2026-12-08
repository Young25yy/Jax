

## Codely Structured Memories

### User

### Feedback
- [2026-12-08 12:16:14] Jax 工程优化偏好的边界：输入系统明确保持旧版 Input（KeyCode 硬编码），不要迁移 Input System；对象池、资源地址字符串常量收敛这类收益低的重构不必做，优先修玩家能感知的问题（音效、数值、关卡可玩性）。

### Project
- [2026-12-08 09:55:32] Jax 工程本地运行方式：Assets/Native/Scenes/HotUpdate.unity 的 Load 组件为 HostPlayMode，指向 http://127.0.0.1:8484/Jax/PC，必须以 8484 端口静态托管 Assets/StreamingAssets/yoo/DefaultPackage 的内容到 URL 路径 /Jax/PC（如 python -m http.server 8484 并以 .codely-cli/httpserver 为根），否则启动卡在“校验失败”；内置包版本 2026-09-28-881 与远端一致时会直接跳过下载。
- [2026-12-08 09:55:38] Jax 工程 .gitignore 排除了几乎全部资源目录（HotUpdate/Audio、Prefabs、Scenes、Models、Textures、Native/* 等，连同 .meta），仓库只含代码与配置；因此新克隆后缺资源，角色/关卡/SO 与 bundle 需另行获取，代码走查时不要依赖资源文件被 git 跟踪。

### Reference
- [2026-12-08 11:49:51] Jax 工程热更打包与本地运行的完整步骤已整理在 Docs/热更打包与运行.md（CompileDll → 复制 .dll.bytes → YooAsset SBP 打包 → 8484 静态服务器），含已踩过的坑表（音效 Release、VolibearAC 缺 attackSpeed、存档写 StreamingAssets、runInBackground 导致编辑器失焦暂停、controller 在 bundle 内需重打包）。
