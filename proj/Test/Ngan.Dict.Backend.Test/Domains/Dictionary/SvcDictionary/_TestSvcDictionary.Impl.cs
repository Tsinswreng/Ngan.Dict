using Tsinswreng.CsTreeTest;
using Ngan.Dict.Core.Shared.Dictionary.Svc;

namespace Ngan.Dict.Backend.Test.Domains.Dictionary;

/// 大模型詞典測試器的組裝實作。
public partial class TestISvcDictionary{
	/// 使用既有詞典服務建立可單獨執行的大模型評估節點。
	public static partial ITestNode MkNode(ISvcDictionary SvcDictionary){
		var Node = new TestNode{
			// 每個測例本身已併發執行五次，節點間不再額外併發以免打爆模型端點。
			Ordered = true,
			NonParallelizable = true,
		};
		// 本測試類有建構子參數（由呼叫端傳入服務），故不走 AddTester 的無參構造，
		// 由呼叫端自己把節點交給它再 Init。
		var Tester = new TestISvcDictionary(SvcDictionary){
			TestNode = Node,
		};
		Tester.Init();
		Tester.Inited = true;
		return Tester.TestNode;
	}

	/// 在獨立節點上掛入 Lookup 行為用例。
	public override partial void Init(){
		RegisterLookup();
	}
}
