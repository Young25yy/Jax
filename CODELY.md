

## Codely Structured Memories

### User

### Feedback
- [2026-12-08 12:16:14] Jax 工程优化偏好的边界：输入系统明确保持旧版 Input（KeyCode 硬编码），不要迁移 Input System；对象池、资源地址字符串常量收敛这类收益低的重构不必做，优先修玩家能感知的问题（音效、数值、关卡可玩性）。
- [2026-12-08 17:08:34] Jax 工程的呈现偏好（2026-12-08 确认）：战斗结算面板只保留「返回主菜单」一个按钮，不要重试；5 个关卡显示各自 Boss 本名（沃利贝尔/亚托克斯/德莱厄斯/瑟提/莫德凯撒），不要「沃利贝尔 Ⅰ」这类罗马数字后缀；后四关模型统一用沃利贝尔（替代未完成的 Boss）且不递增难度，数值都用同一份 Volibear.asset；这是课程设计 demo，资源留本地即可，不必全塞进 AB 包。


### Project
- [2026-12-08 12:55:22] Jax 工程本地热更服务器用的是 nginx：D:\nginx-1.31.3\nginx-1.31.3（listen 8484, root html），站点目录 D:\nginx-1.31.3\nginx-1.31.3\html\Jax\PC 必须与 Assets/StreamingAssets/yoo/DefaultPackage 内容一致；Load 组件为 HostPlayMode 指向 http://127.0.0.1:8484/Jax/PC，版本号不一致会触发下载弹窗，一致则直进。

- [2026-12-08 09:55:38] Jax 工程 .gitignore 排除了几乎全部资源目录（HotUpdate/Audio、Prefabs、Scenes、Models、Textures、Native/* 等，连同 .meta），仓库只含代码与配置；因此新克隆后缺资源，角色/关卡/SO 与 bundle 需另行获取，代码走查时不要依赖资源文件被 git 跟踪。
- [2026-12-08 17:09:10] Jax 工程存档路径定在 Assets/StreamingAssets/Configs/*.json（用户明确要求，便于直接改文件），JsonManager 曾改到 persistentDataPath 后已回退；写入仍保留串行 + 临时文件替换 + 失败日志。真机该目录只读，属课程 demo 的取舍。
- [2026-12-08 20:00:27] Jax 工程结构调整后的职责约定（2026-12-08）：结算与场景跳转统一在 Scripts/Battle/BattleFlow.cs；技能 CD 由 GamePanel 每帧读取 Character 的 QCooldownPercent 等属性（角色不再推 UI 事件，SkillCDData/SkillCDChange 已删除）；技能触发与动画伤害回调放在 Jax.Skills.cs / Volibear.Skills.cs（partial class），主文件只留生命周期/移动/普攻/受伤/结算。
- [2026-12-08 20:00:48] Jax 工程打 YooAsset 包时必须每次用新的版本号：若 Bundles/StandaloneWindows64/DefaultPackage/<版本> 目录已存在，TaskPrepare 会直接抛 ErrorCode115 打包失败（不是覆盖）。踩过两次，报错信息是 "Package output directory exists"。

### Reference
- [2026-12-08 11:49:51] Jax 工程热更打包与本地运行的完整步骤已整理在 Docs/热更打包与运行.md（CompileDll → 复制 .dll.bytes → YooAsset SBP 打包 → 8484 静态服务器），含已踩过的坑表（音效 Release、VolibearAC 缺 attackSpeed、存档写 StreamingAssets、runInBackground 导致编辑器失焦暂停、controller 在 bundle 内需重打包）。
