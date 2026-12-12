// 本進程是彙總 runner：把各測試工程的 MkTree() 掛到自己的根下再統一執行。
// 先 dotnet build，再於 VSCode 調試界面選此專案執行（既有斷點又可連數據庫）。
using Microsoft.Extensions.DependencyInjection;
using Ngan.Dict.Core;
using Ngan.Dict.Backend;
using Ngan.Dict.Backend.Di;
using Ngan.Dict.Backend.Test;
using Ngan.Dict.Core.Test;
using Tsinswreng.CsTreeTest;

namespace Ngan.Dict.Test;

// 彙總組裝器：只掛子樹，不寫用例。
public class NganDictTestMgr: Tester{
	// 彙總入口：只產出測試樹。
	public static ITestNode MkTree(){
		var Tester = new NganDictTestMgr();
		Tester.TestNode = new TestNode{ UniqName = "Ngan.Dict" };
		Tester.Init();
		Tester.Inited = true;
		return Tester.TestNode;
	}

	public override void Init(){
		// 子樹各自持有自己的根節點，掛進來即可；名字不重複才看得懂失敗路徑。
		this.AddTester<CoreTestMgr>();
		this.AddTester<LocalTestMgr>();
	}
}

public static class Program{
	public static async Task<int> Main(){
		// 第一步：裝配依賴並交給全局依賴來源。
		var SvcColct = new ServiceCollection();
		SvcColct
			.SetupCore()
			.SetupLocal()//TODO 改成按需API調用
			.SetupLocalFrontend()
		;
		Ngan.Dict.Core.Di.SvcProvider = SvcColct.BuildServiceProvider();
		AppIniter.Inst.Sp = Ngan.Dict.Core.Di.SvcProvider;
		_ = AppIniter.Inst.Init(default).Result;

		// 第二步：建樹（測試類此刻被實例化並取依賴）。
		var Tree = NganDictTestMgr.MkTree();

		// 第三步：執行並據失敗數決定進程退出碼。
		var Summary = await new TreeTestExecutor().RunEtPrint(Tree);
		return Summary.Failed > 0 ? 1 : 0;
	}
}
