using Ngan.Dict.Core.Test;
using Ngan.Dict.Backend.Test;
using Ngan.Dict.Server.Test.Domains.User.Http;
using Ngan.Dict.Server.Test.Domains.User.Svc;
using Tsinswreng.CsTreeTest;

namespace Ngan.Dict.Server.Test;

// 本進程的總組裝器：收編 Core／Backend 的樹，再掛上 Server 自己的測試。
public class ServerTestMgr: Tester{
	// 本進程對外的入口：只產出測試樹。
	public static ITestNode MkTree(){
		var Tester = new ServerTestMgr();
		Tester.TestNode = new TestNode{ UniqName = "Server" };
		Tester.Init();
		Tester.Inited = true;
		return Tester.TestNode;
	}

	public override void Init(){
		// 共用同一個資料庫，整棵子樹不並行。
		TestNode.Ordered = true;
		TestNode.NonParallelizable = true;
		this.AddTester<CoreTestMgr>();
		this.AddTester<LocalTestMgr>();
		this.AddTester<ServerBizTestMgr>();
	}
}

// 只含 Server 業務與 HTTP 端點測試的組裝器。
public class ServerBizTestMgr: Tester{
	public static ITestNode MkTree(){
		var Tester = new ServerBizTestMgr();
		Tester.TestNode = new TestNode{ UniqName = "ServerBiz" };
		Tester.Init();
		Tester.Inited = true;
		return Tester.TestNode;
	}

	public override void Init(){
		TestNode.Ordered = true;
		TestNode.NonParallelizable = true;
		this.AddTester<TestISvcUser>();
		this.AddTester<TestCtrlrUser>();
	}
}
