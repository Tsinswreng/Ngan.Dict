using Ngan.Dict.Core.Test.Tools.Json.IDictJsonSerializer;
using Ngan.Dict.Core.Test.Tools.Json.AppJsonSerializerTests;
using Ngan.Dict.Core.Test.Sync.IPacker;
using Tsinswreng.CsTreeTest;
using Ngan.Dict.Core.Test.Lib.MsgFmt;
using Ngan.Dict.Core.Test.Lang.ExprRefl;

namespace Ngan.Dict.Core.Test;

// 本程序集的組裝器兼入口：只建樹，不跑用例。
public class CoreTestMgr:Tester{
	// 本程序集對外的入口：只產出測試樹。
	public static ITestNode MkTree(){
		var Tester = new CoreTestMgr();
		// 根節點取程序集短名，被上層收編時才不會與上層的根重名。
		Tester.TestNode = new TestNode{ UniqName = "Core" };
		Tester.Init();
		// 根節點由本方法手工建立，框架不會代為設置這個旗標。
		Tester.Inited = true;
		return Tester.TestNode;
	}

	public override void Init(){
		this.AddTester<TestAppJsonSerializer>();
		this.AddTester<TestIDictJsonSerializer>();
		this.AddTester<TestIPacker>();
		this.AddTester<TestMsgFmt>();
		this.AddTester<TestExprRefl>();
	}
}
