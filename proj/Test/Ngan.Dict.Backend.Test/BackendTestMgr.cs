using Ngan.Dict.Backend.Test.Domains.Word;
using Ngan.Dict.Backend.Test.Domains.StudyPlan;
using Ngan.Dict.Backend.Test.Domains.Kv;
using Ngan.Dict.Backend.Test.CsSql.Repo;
using Ngan.Dict.Backend.Test.CsSql.TblSetter;
using Tsinswreng.CsTreeTest;

namespace Ngan.Dict.Backend.Test;

// 本程序集的組裝器兼入口：只建樹，不跑用例。
public class LocalTestMgr:Tester{
	// 本程序集對外的入口：只產出測試樹。
	public static ITestNode MkTree(){
		var Tester = new LocalTestMgr();
		Tester.TestNode = new TestNode{ UniqName = "Backend" };
		Tester.Init();
		Tester.Inited = true;
		return Tester.TestNode;
	}

	public override void Init(){
		// 資料庫用例共用同一批表，整棵子樹不並行。
		TestNode.Ordered = true;
		TestNode.NonParallelizable = true;
		this.AddTester<TestISvcStudyPlan>();
		this.AddTester<TestISvcWord>();
		this.AddTester<TestISvcWordV2>();
		this.AddTester<TestISvcUserLang>();
		this.AddTester<TestISvcNormLang>();
		this.AddTester<TestISvcNormLangToUserLang>();
		this.AddTester<TestISvcKv>();
		this.AddTester<TestDaoWord>();
		this.AddTester<TestRepo>();
		this.AddTester<TestTblSetter>();
	}
}
