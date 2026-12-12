using Tsinswreng.CsTreeTest;
using Tsinswreng.CsCore;

namespace Ngan.Dict.Core.Test.DictSerializer;

public partial class TestIDictSerializer: Tester{
	
	[Doc(@$"
	#Params([src obj],[target type], [target obj])
	")]
	public Func<obj?, Type, obj?> Deserialize = null!;
	Func<obj?, Type, obj?> de=>Deserialize;
	public override void Init(){
		RegisterDeserialize();

	}
}
