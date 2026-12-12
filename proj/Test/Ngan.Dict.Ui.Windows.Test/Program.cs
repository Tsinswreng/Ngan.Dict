#if false
測試方法:
+ 直接在Ngan.Dict.Ui.Windows.Test中執行 dotnet run (非AOT編譯)
+ 執行以下腳本 在AOT還境下測試
```bash
dotnet publish -c Release -r win-x64
./bin/Release/net10.0/win-x64/publish/Ngan.Dict.Ui.Windows.Test.exe
```
#endif

using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.ApplicationLifetimes;
using Avalonia.Threading;
using Microsoft.Extensions.DependencyInjection;
using Ngan.Dict.Backend;
using Ngan.Dict.Backend.Di;
using Ngan.Dict.Core;
using Ngan.Dict.Core.Shared.Audio;
using Ngan.Dict.Ui;
using Ngan.Dict.Ui.Infra;
using Ngan.Dict.Ui.Test;
using Ngan.Dict.Ui.Views;
using Tsinswreng.CsTreeTest;

namespace Ngan.Dict.Ui.Windows.Test;

internal class Program{
	public static IServiceCollection SvcColct = new ServiceCollection();
	public static IServiceProvider SvcProvdr => Ngan.Dict.Core.Di.SvcProvider;

	// 由 UI 執行緒寫、由 Main 在主機結束後讀，用來決定進程退出碼。
	static int FailedCount = 0;

	[STAThread]
	public static int Main(string[] args){
		var lifetime = new ClassicDesktopStyleApplicationLifetime(){ Args = args };
		AppBuilder.Configure<TestApp>()
			.UsePlatformDetect()
			.SetupWithLifetime(lifetime);

		SvcColct
			.SetupCore()
			.SetupLocal()
			.SetupLocalFrontend()
			.SetupUi()
		;
		SvcColct.AddSingleton<IAudioPlayer, FakeAudioPlayer>();

		var sp = SvcColct.BuildServiceProvider();
		Ngan.Dict.Core.Di.SvcProvider = sp;
		App.SetSvcProvider(sp);
		AppIniter.Inst.Sp = sp;
		_ = AppIniter.Inst.Init(default).Result;

		var sp2 = SvcColct.BuildServiceProvider();
		Ngan.Dict.Core.Di.SvcProvider = sp2;
		App.SetSvcProvider(sp2);

		// 測試類在欄位初始化時就向全局依賴來源取被測對象，故容器就緒後才建樹。
		var Tree = UiWindowsTestMgr.MkTree();

		lifetime.MainWindow = new MainWindow();

		Dispatcher.UIThread.UnhandledException += (s, e) => {
			Console.Error.WriteLine($"[TEST] Unhandled UI exception: {e.Exception?.GetBaseException()?.Message}");
			e.Handled = true;
		};

		Dispatcher.UIThread.Post(async () => {
			try{
				_ = MainView.Inst;
				ITestExecutor Executor = new TreeTestExecutor();
				var Summary = await Executor.RunEtPrint(Tree);
				FailedCount = Summary.Failed;
			}catch(Exception Ex){
				Console.Error.WriteLine(Ex);
				FailedCount = int.MaxValue;
			}
			lifetime.Shutdown();
		});

		lifetime.Start(args);
		return FailedCount > 0 ? 1 : 0;
	}

	private sealed class TestApp: Application{
		public override void Initialize(){}
		public override void OnFrameworkInitializationCompleted(){}
	}
}
