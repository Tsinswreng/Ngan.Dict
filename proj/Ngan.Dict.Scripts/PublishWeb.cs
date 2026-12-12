namespace Ngan.Dict.Scripts;

using Tsinswreng.CsSh;
using static Tsinswreng.CsSh.ShGlobal;

/// 發布 Ngan.Dict 瀏覽器端。
internal static partial class PublishWeb{
	internal static async Task Main(ISCtx Ctx, CT Ct){
		var ProjectDir = Ctx.RootDir/"proj/Frontend/Ngan.Dict.Browser";
		Cd(ProjectDir);
		await Exe("dotnet", ["publish", "-c", "Release"], Ct);
	}
}
