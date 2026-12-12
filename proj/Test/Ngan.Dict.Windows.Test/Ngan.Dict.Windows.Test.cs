#if false
測試方法:
+ 直接在Ngan.Dict.Windows.Test中執行 dotnet run (非AOT編譯)
+ 執行以下腳本 在AOT還境下測試
```bash
dotnet publish -c Release -r win-x64
./bin/Release/net10.0/win-x64/publish/Ngan.Dict.Windows.Test.exe
```
#endif

using Microsoft.Extensions.DependencyInjection;
using Ngan.Dict.Core;
using Ngan.Dict.Backend;
using Ngan.Dict.Backend.Di;
using Tsinswreng.CsTreeTest;

namespace Ngan.Dict.Windows.Test;

// 進程入口：三步固定——裝配依賴、建樹、跑樹。
internal class Program{
	public static IServiceCollection SvcColct = new ServiceCollection();
	public static IServiceProvider SvcProvdr => Ngan.Dict.Core.Di.SvcProvider;

	public static async Task<int> Main(string[] args){
		SvcColct
			.SetupCore()
			.SetupLocal()
			.SetupLocalFrontend()
		;
		// 測試類在欄位初始化時就向全局依賴來源取被測對象，故容器必須先就緒。
		Ngan.Dict.Core.Di.SvcProvider = SvcColct.BuildServiceProvider();
		AppIniter.Inst.Sp = SvcProvdr;
		_ = AppIniter.Inst.Init(default).Result;

		var Tree = WindowsTestMgr.MkTree();
		var Summary = await new TreeTestExecutor().RunEtPrint(Tree);
		return Summary.Failed > 0 ? 1 : 0;
	}
}
