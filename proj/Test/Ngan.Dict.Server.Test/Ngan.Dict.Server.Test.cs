using Microsoft.Extensions.DependencyInjection;
using Ngan.Dict.Core;
using Ngan.Dict.Core.Infra.Url;
using Ngan.Dict.Backend.Di;
using Ngan.Dict.Server;
using Ngan.Dict.Server.Http;
using Ngan.Dict.Server.Infra.Cfg;
using Ngan.Dict.Core.Infra.Log;
using Microsoft.Extensions.Logging;
using Tsinswreng.CsTreeTest;

namespace Ngan.Dict.Server.Test;

// 進程入口：三步固定——裝配依賴、建樹、跑樹。
internal class Program{
	public static IServiceCollection SvcColct = new ServiceCollection();
	public static IServiceProvider SvcProvdr => Ngan.Dict.Core.Di.SvcProvider;

	public static async Task<int> Main(string[] args){
		AppLog.UseConsoleLogger(nameof(Ngan.Dict.Server.Test), LogLevel.Information);
		BaseDirMgr.Inst._BaseDir = Directory.GetCurrentDirectory();

		var serverCfgPath = TestCfg.GetServerCfgPath(args);
		ServerCfg.Inst.LoadFromArgs([serverCfgPath]);

		SvcColct
			.AddLogging()
			.SetupCore()
			.SetupServer()
			.SetupCommonBackend()
		;
		// 測試類在欄位初始化時就向全局依賴來源取被測對象，故容器必須先就緒。
		Ngan.Dict.Core.Di.SvcProvider = SvcColct.BuildServiceProvider();

		await ServerTestBootstrap.EnsureServerDbReady(SvcProvdr, default);

		var Tree = ServerTestMgr.MkTree();
		var Summary = await new TreeTestExecutor().RunEtPrint(Tree);
		return Summary.Failed > 0 ? 1 : 0;
	}
}
