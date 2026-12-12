using Ngan.Dict.Core.Word.Svc;
using Ngan.Dict.Backend.Word.Dao;
using Tsinswreng.CsTreeTest;

namespace Ngan.Dict.Backend.Test.Domains.Word;


public class TestDaoWord:Tester{
	readonly DaoWord DaoWord = GetRSvc<DaoWord>();
	public override void Init(){
		this.AddTestCase(nameof(TestDaoWord) + ".2026_0312_095035", async(o)=>{
			return NIL;
		});
	}

}
