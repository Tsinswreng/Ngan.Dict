using Ngan.Dict.Core.Test;
using Ngan.Dict.Backend.Test;
using Ngan.Dict.Windows.Test.Frontend.User.Svc;
using Tsinswreng.CsTreeTest;

namespace Ngan.Dict.Windows.Test;

// 本進程的總組裝器：收編 Core／Backend 的樹，再掛上 Windows 頭自己的測試。
public class WindowsTestMgr:Tester{
	public static ITestNode MkTree(){
		var Tester = new WindowsTestMgr();
		Tester.TestNode = new TestNode{ UniqName = "Windows" };
		Tester.Init();
		Tester.Inited = true;
		return Tester.TestNode;
	}

	public override void Init(){
		this.AddTester<LocalTestMgr>();
		this.AddTester<CoreTestMgr>();
		this.AddTester<TestSvcTokenStorage>();
	}
}
