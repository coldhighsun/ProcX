# ProcX

[![CI](https://github.com/coldhighsun/ProcX/actions/workflows/ci.yml/badge.svg)](https://github.com/coldhighsun/ProcX/actions/workflows/ci.yml) [![License: MIT](https://img.shields.io/github/license/coldhighsun/ProcX)](LICENSE) [![.NET 11](https://img.shields.io/badge/.NET-11-512BD4?logo=dotnet)](https://dotnet.microsoft.com/download/dotnet/11.0) ![Platform: Windows 10 | 11 (x64)](https://img.shields.io/badge/platform-Windows%2010%20%7C%2011%20(x64)-0078D4?logo=windows)

[English](README.md) | [简体中文](README.zh-Hans.md) | **繁體中文**

一個開放原始碼的 Windows 工作管理員替代品，使用 WPF 和 .NET 11 建置。

## 功能

- 即時處理程序清單：CPU、記憶體（私用工作集）、認可大小、執行緒數、控制代碼數、優先順序、使用者、路徑
- 排序、搜尋（名稱、PID、使用者、路徑）以及父/子處理程序**樹狀檢視**
- **結束工作**和**結束處理程序樹狀結構**（先結束子處理程序），結束重要系統處理程序前會顯示警告
- 詳細資料面板：命令列、架構、權限提升狀態和完整性層級、**執行緒**（含起始位址符號）、已載入的**模組**和開啟的**控制代碼**
- 設定**優先順序**和 **CPU 同質性**
- 可選擇**取代 Windows 工作管理員**（按 Ctrl+Shift+Esc 即開啟 ProcX）
- 淺色、深色或跟隨系統的佈景主題，更新速度可自訂
- 支援英文、簡體中文和繁體中文介面（預設跟隨 Windows 顯示語言）
- 處理程序識別由 PID 加建立時間組成，因此被重複使用的 PID 不會被誤認為原來的處理程序

## 下載

每個發行版本包含三個檔案：

| 檔案 | 需要安裝 .NET？ | 說明 |
| --- | --- | --- |
| `ProcX-<version>-win-x64-setup.exe` | 否 | 安裝程式，含開始功能表項目和解除安裝程式 |
| `ProcX-<version>-win-x64-self-contained.zip` | 否 | 可攜式資料夾，不需要執行階段 |
| `ProcX-<version>-win-x64-framework-dependent.zip` | 是，[.NET 11 桌面執行階段](https://dotnet.microsoft.com/download/dotnet/11.0) | 可攜式資料夾 |

`SHA256SUMS.txt` 列出各檔案的總和檢查碼。二進位檔案未經程式碼簽署，因此初次執行時 Windows SmartScreen 可能會顯示警告。

系統需求：Windows 10 1809 或更新版本 / Windows 11，64 位元。

## 取代 Windows 工作管理員

開啟 *設定 → 取代 Windows 工作管理員*。之後 ProcX 會將自己註冊為 `taskmgr.exe` 的
[映像檔執行選項](https://learn.microsoft.com/windows-hardware/drivers/debugger/gflags-overview)偵錯程式，
因此按 Ctrl+Shift+Esc 以及其他任何啟動工作管理員的方式都會開啟 ProcX。

- 變更此設定需要系統管理員權限；ProcX 會透過標準的 UAC 提示要求權限。
- 啟用期間，原本的工作管理員無法啟動。
- 如果註冊的檔案消失（例如移動或刪除了 ProcX），工作管理員將完全無法開啟。
  ProcX 會在啟動時偵測到這種情況並提示修復。當取代設定指向已安裝的副本時，安裝程式的解除安裝程式會自動關閉該取代設定。
- 若要在沒有 ProcX 的情況下關閉，請在以系統管理員身分執行的 PowerShell 中執行：

```powershell
Remove-ItemProperty -Path 'HKLM:\SOFTWARE\Microsoft\Windows NT\CurrentVersion\Image File Execution Options\taskmgr.exe' -Name Debugger
```

## 設定

儲存在 `%LocalAppData%\ProcX\settings.json`。刪除該檔案即可重設所有設定。

介面語言（*設定 → 語言*）可選 *跟隨系統*、English、简体中文或繁體中文。變更後需重新啟動 ProcX 才會生效。

## 建置

需要 .NET 11 SDK（請參閱 `global.json`）。

```powershell
dotnet build
dotnet test
dotnet run --project src/ProcX.App
```

### 發行檔案

```powershell
./build/publish.ps1                 # 將三個檔案輸出到 artifacts/<version>/
./build/publish.ps1 -SkipInstaller  # 僅產生兩個 zip 檔案
```

安裝程式使用 [Inno Setup 7](https://jrsoftware.org/isinfo.php) 建置
（`winget install JRSoftware.InnoSetup.7`）；如果 `ISCC.exe` 不在預設位置，請傳入 `-IsccPath`。
版本號碼透過 [MinVer](https://github.com/adamralph/minver) 取自最新的 git 標籤 `v<major>.<minor>.<patch>`；未加標籤的提交會帶有 `-preview.0.<height>` 後綴。

## 專案結構

| 專案 | 用途 |
| --- | --- |
| `ProcX.Domain` | 純模型與演算法（處理程序識別、樹狀結構建置、CPU 使用率） |
| `ProcX.Application` | 服務抽象、取樣與差異計算、設定 |
| `ProcX.Infrastructure` | Win32 / NT API 實作、登錄、JSON 設定 |
| `ProcX.App` | WPF 使用者介面與組合根 |
| `build/` | 發行指令碼與 Inno Setup 安裝程式指令碼 |

## 已知限制

- 不支援在邏輯處理器超過 64 個（存在多個處理器群組）的系統上設定 CPU 同質性。
- 尚無應用程式圖示。
- 詳細資料面板中的部分值（如執行緒狀態、架構和完整性層級）以及技術術語（PID、TID、CPU）未翻譯。

## 授權

[MIT](LICENSE)
