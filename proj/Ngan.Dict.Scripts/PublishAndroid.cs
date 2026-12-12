namespace Ngan.Dict.Scripts;

using Tsinswreng.CsSh;
using static Tsinswreng.CsSh.ShGlobal;

/// 發布 Ngan.Dict Android APK（常規 Mono 執行時）。
internal static partial class PublishAndroid{
	internal static async Task Main(ISCtx Ctx, CT Ct){
		Cd(Ctx.RootDir/"proj/Frontend/Ngan.Dict.Android");
		await Exe("dotnet", ["publish", "-c", "Release", "-p:AllowMissingPrunePackageData=true"], Ct);
	}
}
