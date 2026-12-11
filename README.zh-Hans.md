# ProcX

[![CI](https://github.com/coldhighsun/ProcX/actions/workflows/ci.yml/badge.svg)](https://github.com/coldhighsun/ProcX/actions/workflows/ci.yml) [![License: MIT](https://img.shields.io/github/license/coldhighsun/ProcX)](LICENSE) [![.NET 11](https://img.shields.io/badge/.NET-11-512BD4?logo=dotnet)](https://dotnet.microsoft.com/download/dotnet/11.0) ![Platform: Windows 10 | 11 (x64)](https://img.shields.io/badge/platform-Windows%2010%20%7C%2011%20(x64)-0078D4?logo=windows)

[English](README.md) | **简体中文** | [繁體中文](README.zh-Hant.md)

一个开源的 Windows 任务管理器替代品，使用 WPF 和 .NET 11 构建。

## 功能

- 实时进程列表：CPU、内存（专用工作集）、提交大小、线程数、句柄数、优先级、用户、路径
- 排序、搜索（名称、PID、用户、路径）以及父/子进程**树状视图**
- **结束任务**和**结束进程树**（先结束子进程），结束关键系统进程前会给出警告
- 详细信息面板：命令行、体系结构、权限提升状态和完整性级别、**线程**（含起始地址符号）、已加载的**模块**和打开的**句柄**
- 设置**优先级**和 **CPU 相关性**
- 可选**替换 Windows 任务管理器**（按 Ctrl+Shift+Esc 打开 ProcX）
- 浅色、深色或跟随系统的主题，更新速度可配置
- 支持英文、简体中文和繁体中文界面（默认跟随 Windows 显示语言）
- 进程标识由 PID 加创建时间组成，因此被复用的 PID 不会被误认为原来的进程

## 下载

每个发布版本包含三个文件：

| 文件 | 需要安装 .NET？ | 说明 |
| --- | --- | --- |
| `ProcX-<version>-win-x64-setup.exe` | 否 | 安装程序，带开始菜单项和卸载程序 |
| `ProcX-<version>-win-x64-self-contained.zip` | 否 | 便携文件夹，无需运行时 |
| `ProcX-<version>-win-x64-framework-dependent.zip` | 是，[.NET 11 桌面运行时](https://dotnet.microsoft.com/download/dotnet/11.0) | 便携文件夹 |

`SHA256SUMS.txt` 列出了各文件的校验值。二进制文件未经代码签名，因此首次运行时 Windows SmartScreen 可能会发出警告。

系统要求：Windows 10 1809 或更高版本 / Windows 11，64 位。

## 替换 Windows 任务管理器

打开 *设置 → 替换 Windows 任务管理器*。之后 ProcX 会将自己注册为 `taskmgr.exe` 的
[映像文件执行选项](https://learn.microsoft.com/windows-hardware/drivers/debugger/gflags-overview)调试器，
因此按 Ctrl+Shift+Esc 以及其他任何启动任务管理器的方式都会打开 ProcX。

- 更改此设置需要管理员权限；ProcX 会通过标准的 UAC 提示请求权限。
- 启用期间，原来的任务管理器无法启动。
- 如果注册的文件消失（例如移动或删除了 ProcX），任务管理器将完全无法打开。
  ProcX 会在启动时检测到这种情况并提示修复。当替换指向已安装的副本时，安装程序的卸载程序会自动关闭该替换。
- 若要在没有 ProcX 的情况下关闭，请在提升权限的 PowerShell 中运行：

```powershell
Remove-ItemProperty -Path 'HKLM:\SOFTWARE\Microsoft\Windows NT\CurrentVersion\Image File Execution Options\taskmgr.exe' -Name Debugger
```

## 设置

保存在 `%LocalAppData%\ProcX\settings.json`。删除该文件即可重置所有设置。

界面语言（*设置 → 语言*）可选 *跟随系统*、English、简体中文或繁體中文。更改后需重启 ProcX 才会生效。

## 构建

需要 .NET 11 SDK（参见 `global.json`）。

```powershell
dotnet build
dotnet test
dotnet run --project src/ProcX.App
```

### 发布文件

```powershell
./build/publish.ps1                 # 将三个文件输出到 artifacts/<version>/
./build/publish.ps1 -SkipInstaller  # 仅生成两个 zip 文件
```

安装程序使用 [Inno Setup 7](https://jrsoftware.org/isinfo.php) 构建
（`winget install JRSoftware.InnoSetup.7`）；如果 `ISCC.exe` 不在默认位置，请传入 `-IsccPath`。
版本号通过 [MinVer](https://github.com/adamralph/minver) 取自最新的 git 标签 `v<major>.<minor>.<patch>`；未打标签的提交会带有 `-preview.0.<height>` 后缀。

## 项目结构

| 项目 | 用途 |
| --- | --- |
| `ProcX.Domain` | 纯模型与算法（进程标识、树构建、CPU 使用率） |
| `ProcX.Application` | 服务抽象、采样与差异计算、设置 |
| `ProcX.Infrastructure` | Win32 / NT API 实现、注册表、JSON 设置 |
| `ProcX.App` | WPF 用户界面与组合根 |
| `build/` | 发布脚本与 Inno Setup 安装程序脚本 |

## 已知限制

- 不支持在逻辑处理器超过 64 个（存在多个处理器组）的系统上设置 CPU 相关性。
- 暂无应用程序图标。
- 详细信息面板中的部分值（如线程状态、体系结构和完整性级别）以及技术术语（PID、TID、CPU）未翻译。

## 许可证

[MIT](LICENSE)
