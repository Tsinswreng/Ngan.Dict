using Tsinswreng.CsTreeTest;
using Tsinswreng.CsCore;
using Jeffijoe.MessageFormat;

namespace Ngan.Dict.Core.Test.Lib.MsgFmt;

public partial class TestMsgFmt: Tester{
	MessageFormatter MsgFmt = new();
	public override void Init(){
		this.AddTestCase(nameof(TestMsgFmt) + "." + "SimpleCondition", async(o)=>{
			var template = "there are {0, plural, =0 {zero} =1 {one} =2 {two} other {#}}";
			{
				var got = MsgFmt.FormatMessage(template, new Dictionary<str, obj?>(){
					["0"]=4
				});
				//System.Console.WriteLine(got);
			}
			
			
			return NIL;
		});
		
	}
}
