namespace Ngan.Dict.Scripts;

using Tsinswreng.CsSh;
using static Tsinswreng.CsSh.ShGlobal;

/// 發布並打包 Ngan.Dict Linux 端。
internal static partial class PublishLinux{
	internal static async Task Main(ISCtx Ctx, CT Ct){
		var ProjectDir = Ctx.RootDir/"proj/Frontend/Ngan.Dict.Linux";
		var PublishDir = ProjectDir/"bin/Release"/Ctx.Tfm/"linux-x64/publish";
		var PublishNoPdbDir = ProjectDir/"bin/Release"/Ctx.Tfm/"linux-x64/publishNoPdb";
		var ArchivePath = ProjectDir/"bin/Release"/Ctx.Tfm/"linux-x64/Ngan.Dict.Linux.tar.gz";
		var OldPublishDir = ProjectDir/"publishOld";

		// 沿用原本的流程：進入專案目錄一次，之後用相對命令路徑。
		Cd(ProjectDir);
		await Rm(OldPublishDir, Ct);
		if (await Exists(PublishDir, Ct)){
			await Mv(PublishDir, OldPublishDir, Ct);
		}
		await Exe("dotnet", ["publish", "-c", "Release", "-r", "linux-x64"], Ct);
		await Rm(OldPublishDir, Ct);
		await CpAssets.Main(Ctx, Ct);

		await Rm(PublishNoPdbDir, Ct);
		await Cp(PublishDir/"*", PublishNoPdbDir, Ct);
		foreach (var Entry in Glob(PublishNoPdbDir/"**/*.pdb")){
			await Rm(Entry, Ct);
		}
		await Rm(ArchivePath, Ct);
		Cd(PublishNoPdbDir);
		await Exe("tar", ["-czf", ArchivePath, "."], Ct);
		await Mv(ArchivePath, PublishNoPdbDir/"Ngan.Dict.Linux.tar.gz", Ct);
	}
}
