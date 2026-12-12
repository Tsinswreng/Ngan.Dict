namespace Ngan.Dict.Scripts;

using Tsinswreng.CsSh;
using static Tsinswreng.CsSh.ShGlobal;

/// 把外部執行期資源同步到各 Ngan.Dict 輸出目錄或 Android 資源目錄。
///
/// 資源本身在**工作區根**（`Ngan/ExternalRsrc`、`Ngan/ExternalRsrc.__Private`），
/// 不在產品倉庫內；故以產品根上一層定位。
internal static partial class CpAssets{
	/// Windows 前端 Debug 輸出目錄。
	/// CpAssets 與 RunWin 共用同一份路徑，避免兩處各寫一份而走鐘。
	internal static Pth WindowsDebugDir(ISCtx Ctx){
		return Ctx.RootDir/"proj/Frontend/Ngan.Dict.Windows/bin/Debug"/Ctx.Tfm;
	}

	/// 複製公開與私有資源到各平臺目的地。
	internal static async Task Main(ISCtx Ctx, CT Ct){
		// step 1: 定位。產品根用 Ctx.RootDir；外部資源在工作區根，故上一層。
		var Workspace = FullPath(Ctx.RootDir/"..");
		var PublicResources = Workspace/"ExternalRsrc";
		var PrivateResources = Workspace/"ExternalRsrc.__Private";
		var Dict = Ctx.RootDir;
		var FrontendProjects = Dict/"proj/Frontend";
		var ServerProjects = Dict/"Ngan.Dict.Server";
		var LinuxDebug = FrontendProjects/"Ngan.Dict.Linux/bin/Debug"/Ctx.Tfm;
		var LinuxPublish = FrontendProjects/"Ngan.Dict.Linux/bin/Release"/Ctx.Tfm/"linux-x64/publish";
		var WindowsPublish = FrontendProjects/"Ngan.Dict.Windows/bin/Release"/Ctx.Tfm/"win-x64/publish";
		var AndroidAssets = FrontendProjects/"Ngan.Dict.Android/Assets";
		var WebDebug = ServerProjects/"Ngan.Dict.Server.Http/bin/Debug"/Ctx.Tfm;
		var WebResources = ServerProjects/"ExternalRsrc";

		// Windows 的 Debug 目錄另拆成獨立入口，供 RunWin 在建置後單獨呼叫。
		await CpWindowsDebug(Ctx, Ct);
		await CopyPair(PublicResources, PrivateResources, LinuxDebug, Ct);
		await CopyPair(PublicResources, PrivateResources, LinuxPublish, Ct);

		// Windows publish 只放公開資源；私有檔不隨發布物散佈。
		await Cp(PublicResources/"*", WindowsPublish, Ct);

		// Android 也只放公開資源，與原建置流程的資源政策一致。
		await Cp(PublicResources/"*", AndroidAssets, Ct);
		await Cp(WebResources/"*", WebDebug, Ct);
	}

	/// 只把公開與私有資源同步到 Windows 前端的 Debug 輸出目錄。
	/// RunWin 在建置後呼叫，讓本機啟動前一定拿到最新的設定與資源。
	internal static async Task CpWindowsDebug(ISCtx Ctx, CT Ct){
		var Workspace = FullPath(Ctx.RootDir/"..");
		await CopyPair(
			Workspace/"ExternalRsrc",
			Workspace/"ExternalRsrc.__Private",
			WindowsDebugDir(Ctx),
			Ct
		);
	}

	/// 依「先公開、後私有」的順序複製兩棵資源樹。
	/// 私有樹與公開樹有同名檔（如 `Ngan.Dict.jsonc`），私有版才是有本機值的那份，
	/// 故一律覆蓋——等同舊 shell 流程的 `cp -rf` 語義。
	private static async Task CopyPair(Pth PublicResources, Pth PrivateResources, Pth Destination, CT Ct){
		var Options = new CpOptions(Overwrite: true);
		await Cp(PublicResources/"*", Destination, Options, Ct);
		await Cp(PrivateResources/"*", Destination, Options, Ct);
	}
}
