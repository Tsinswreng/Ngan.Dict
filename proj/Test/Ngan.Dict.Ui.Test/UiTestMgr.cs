using Ngan.Dict.Ui.Test.Views.Word.WordEditV2;
using Tsinswreng.CsTreeTest;

namespace Ngan.Dict.Ui.Test;

// 本程序集的組裝器兼入口：只建樹，不跑用例。
public class UiTestMgr : Tester {
	// 本程序集對外的入口：只產出測試樹。
	public static ITestNode MkTree(){
		var Tester = new UiTestMgr();
		Tester.TestNode = new TestNode{ UniqName = "Ui" };
		Tester.Init();
		Tester.Inited = true;
		return Tester.TestNode;
	}

	public override void Init() {
		// UI 操作搶同一批控件與資料庫，整棵子樹不並行。
		TestNode.Ordered = true;
		TestNode.NonParallelizable = true;
		this.AddTester<TestViewWordEditV2>();
	}
}
