namespace Ngan.Dict.Scripts;

using Tsinswreng.CsSh;
using static Tsinswreng.CsSh.ShGlobal;

/// 發布 Ngan.Dict.Windows.Test 為 win-x64 NativeAOT 並在 AOT 環境下運行測試。
internal static partial class TestWinAot{
	internal static async Task Main(ISCtx Ctx, CT Ct){
		var ProjectDir = Ctx.RootDir/"proj/Ngan.Dict.Test/Ngan.Dict.Windows.Test";
		var PublishExe = ProjectDir/"bin/Release"/Ctx.Tfm/"win-x64/publish/Ngan.Dict.Windows.Test.exe";

		// 先以 NativeAOT 發布（csproj 已設 PublishAot=true），再運行發布物，
		// 驗證 AOT 剪裁後測試仍全部通過。
		Cd(ProjectDir);
		await Exe("dotnet", ["publish", "-c", "Release", "-r", "win-x64"], Ct);
		// 測試輸出必須轉送終端，否則看不到結果。
		await Cmd(PublishExe, [], Ct).Out(Ct);
	}
}
