namespace Ngan.Dict.Scripts;

using System.Runtime.CompilerServices;
using Tsinswreng.CsSh;
using static Tsinswreng.CsSh.ShGlobal;

/// 子命令共用的執行上下文。
/// dispatcher 統一建立並填入專案固定事實，子命令直接取用，不各自解析路徑。
public interface ISCtx{
	/// Ngan.Dict 產品倉庫根目錄（`Ngan.Dict/`）；各命令以此定位 `proj/` 下專案。
	public Pth RootDir{get;set;}

	/// 目標框架（TFM），與 `proj/*/Directory.Build.props` 的 `TargetFramework` 同步；
	/// 決定構建／發布輸出路徑（如 `net11.0`）。升級 TFM 時此處需同步更新。
	public str Tfm{get;set;}

	/// 命令名之後的其餘引數；各命令自行解析，dispatcher 不解釋。
	public IList<str> Args{get;set;}
}

/// dispatcher 使用的上下文實現。
public class SCtx:ISCtx{
	public Pth RootDir{get;set;}

	/// 默認空串，dispatcher 建立時必定覆蓋，故不允許為 null。
	public str Tfm{get;set;} = "";

	/// 預設空清單，dispatcher 建立時必定覆蓋。
	public IList<str> Args{get;set;} = [];
}

/// Ngan.Dict 維護腳本的命令列入口。
/// 第一個引數選擇具體腳本；其餘引數交給該腳本自行解析。
///
/// 本專案（`proj/Ngan.Dict.Scripts`）下的命令一律「一命令一檔」，不拆分 `Xxx.cs` 與 `Xxx.Impl.cs`。
/// 這些是開發期維護腳本，不是業務程式碼；拆檔只增加來回跳檔的成本。
/// 其他專案（業務、庫）仍遵守聲明與實現分離。
internal static partial class Program{
	/// 將命令列入口分派至具名腳本。
	internal static async Task Main(str[] Args){
		var Ct = default(CT);

		// Program.cs 位於 <產品根>/proj/Ngan.Dict.Scripts；上推兩級得到產品倉庫根。
		var Root = FullPath(DirName(OwnPath())/"../..");

		// step 1: 建立統一的子命令上下文，所有子命令都從中取得 RootDir、Tfm。
		ISCtx Ctx = new SCtx {
			RootDir = Root,
			// 與 proj/*/Directory.Build.props 的 TargetFramework 同步；升級 TFM 時兩處一起改。
			Tfm = "net11.0",
			// 首個引數是命令名，其餘交給命令自己解析。
			Args = Args.Skip(1).ToList(),
		};

		if(Args.Length == 0){
			PrintUsage();
			return;
		}

		// step 2: 依首個引數分派；新命令在此與 PrintUsage 各加一行。
		try{
			await Dispatch(Ctx, Ct, Args[0]);
		}catch(Exception Ex){
			// 發布類命令的失敗多數是「哪個路徑不存在」這類已知情況，
			// 直接把訊息印出來即可；堆疊留給偵錯，不佔畫面。
			Console.Error.WriteLine(Ex.Message);
			Environment.ExitCode = 1;
		}
	}

	/// 依命令名分派；與 Main 分開，讓 Main 只負責建立上下文與錯誤顯示。
	private static async Task Dispatch(ISCtx Ctx, CT Ct, str Name){
		switch(Name){
			case nameof(CpAssets):
				await CpAssets.Main(Ctx, Ct);
				break;
			case nameof(GenAppJsonCtx):
				await GenAppJsonCtx.Main(Ctx, Ct);
				break;
			case nameof(PublishWeb):
				await PublishWeb.Main(Ctx, Ct);
				break;
			case nameof(PublishWin):
				await PublishWin.Main(Ctx, Ct);
				break;
			case nameof(PublishLinux):
				await PublishLinux.Main(Ctx, Ct);
				break;
			case nameof(PublishAndroid):
				await PublishAndroid.Main(Ctx, Ct);
				break;
			case nameof(PublishAndroidNativeAot):
				await PublishAndroidNativeAot.Main(Ctx, Ct);
				break;
			case nameof(TestWinAot):
				await TestWinAot.Main(Ctx, Ct);
				break;
			case nameof(RunWin):
				await RunWin.Main(Ctx, Ct);
				break;
			case nameof(RunBrowser):
				await RunBrowser.Main(Ctx, Ct);
				break;
			default:
				throw new ArgumentException($"Unknown Ngan.Dict script: {Name}.");
		}
	}

	/// 列出可由 dotnet run -- <入口> 呼叫的腳本名稱。
	private static void PrintUsage(){
		Console.Error.WriteLine("Usage: dotnet run --project proj/Ngan.Dict.Scripts -- <entry>");
		Console.Error.WriteLine("Entries: CpAssets, GenAppJsonCtx, PublishWeb, PublishWin, PublishLinux, PublishAndroid, PublishAndroidNativeAot, TestWinAot, RunWin, RunBrowser");
		Console.Error.WriteLine("CpAssets：把 ExternalRsrc／ExternalRsrc.__Private 同步到各輸出目錄與 Android Assets。");
		Console.Error.WriteLine("GenAppJsonCtx：改過 DTO／實體／強類型 Id 之後跑一次，重寫 proj/Ngan.Dict.Core/Tsinswreng.SrcGen/Ngan.Dict.Gen.g.cs。");
		Console.Error.WriteLine("PublishWin／PublishLinux：Release 發布、同步資源、去掉 pdb 並打成 tar.gz。");
		Console.Error.WriteLine("PublishWeb：Release 發布瀏覽器端。");
		Console.Error.WriteLine("PublishAndroid：Release 發布 Android APK（Mono 執行時）。");
		Console.Error.WriteLine("PublishAndroidNativeAot：在 WSL／Linux 環境以 NativeAOT 發布 Android APK。");
		Console.Error.WriteLine("TestWinAot：以 win-x64 NativeAOT 發布並運行 Ngan.Dict.Windows.Test。");
		Console.Error.WriteLine("RunWin：以 Debug 建置並啟動 Windows 桌面 GUI。");
		Console.Error.WriteLine("RunBrowser：啟動瀏覽器端 Web UI（其餘引數轉給 dotnet run）。");
	}

	/// 讓編譯器提供腳本源文件路徑，故腳本不依賴啟動時的當前目錄。
	private static str OwnPath([CallerFilePath] str CallerPath = ""){
		return CallerPath;
	}
}
