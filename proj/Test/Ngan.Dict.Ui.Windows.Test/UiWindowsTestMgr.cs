using Ngan.Dict.Core.Test;
using Ngan.Dict.Backend.Test;
using Ngan.Dict.Ui.Test;
using Tsinswreng.CsTreeTest;

namespace Ngan.Dict.Ui.Windows.Test;

// 本進程的總組裝器：收編 Core／Backend／Ui 的樹。
public class UiWindowsTestMgr:Tester{
	public static ITestNode MkTree(){
		var Tester = new UiWindowsTestMgr();
		Tester.TestNode = new TestNode{ UniqName = "UiWindows" };
		Tester.Init();
		Tester.Inited = true;
		return Tester.TestNode;
	}

	public override void Init(){
		TestNode.Ordered = true;
		TestNode.NonParallelizable = true;
		this.AddTester<LocalTestMgr>();
		this.AddTester<CoreTestMgr>();
		this.AddTester<UiTestMgr>();
	}
}
