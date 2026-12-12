# Ngan.Dict.Scripts

Ngan.Dict 的開發期維護腳本。一命令一檔，不拆 `Xxx.cs` 與 `Xxx.Impl.cs`；
命令的宣告、說明與實現都在同一個檔案，結構與 `TswgCsTpl_App` 的維護腳本一致。

## 用法

```sh
dotnet run --project proj/Ngan.Dict.Scripts -- <命令>
```

首個引數是命令名，其餘引數留給該命令自行解析。

## 命令

- `CpAssets`：把工作區根的 `ExternalRsrc`／`ExternalRsrc.__Private` 同步到各輸出目錄與 Android Assets。
- `GenAppJsonCtx`：以 Roslyn 分析 `proj/Ngan.Dict.Core`，重寫
  `proj/Ngan.Dict.Core/Tsinswreng.SrcGen/Ngan.Dict.Gen.g.cs`。
  改過 DTO／實體／強類型 Id 之後跑一次。
- `PublishWeb`：Release 發布瀏覽器端。
- `PublishWin`：Release 發布 Windows、同步資源、去 pdb、打成 `tar.gz`。
- `PublishLinux`：同上，目標為 linux-x64。
- `PublishAndroid`：Release 發布 Android APK（Mono 執行時）。
- `PublishAndroidNativeAot`：在 WSL／Linux 環境以 NativeAOT 發布 Android APK。
- `TestWinAot`：以 win-x64 NativeAOT 發布並運行 `Ngan.Dict.Windows.Test`。
- `RunWin`：以 Debug 建置並啟動 Windows 桌面 GUI。

`ISCtx` 由 dispatcher 統一建立，提供 `RootDir`（產品根）、`Tfm`（`net11.0`，與
`proj/*/Directory.Build.props` 的 `TargetFramework` 同步）與 `Args`。
