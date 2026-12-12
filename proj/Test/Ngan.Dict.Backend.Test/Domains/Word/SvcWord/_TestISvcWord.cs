using Ngan.Dict.Core.Shared.Word.Svc;
using Tsinswreng.CsTreeTest;

namespace Ngan.Dict.Backend.Test.Domains.Word;

public partial class TestISvcWord:Tester{
	readonly ISvcWord SvcWord = GetRSvc<ISvcWord>();
	
	public override void Init(){

		
	}
}
