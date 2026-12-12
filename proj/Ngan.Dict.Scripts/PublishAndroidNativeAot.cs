namespace Ngan.Dict.Scripts;

using Tsinswreng.CsSh;
using static Tsinswreng.CsSh.ShGlobal;

/// 在 WSL／其他備妥 Android 工具鏈的 Linux 環境，以 NativeAOT 發布 Android APK。
internal static partial class PublishAndroidNativeAot{
	internal static async Task Main(ISCtx Ctx, CT Ct){
		var ProjectDir = Ctx.RootDir/"proj/Frontend/Ngan.Dict.Android";
		var Project = ProjectDir/"Ngan.Dict.Android.csproj";
		var Sdk = GetEnv("ANDROID_SDK_DIRECTORY") ?? "/mnt/d/ENV/Android/Sdk";
		var Ndk = GetEnv("ANDROID_NDK_DIRECTORY") ?? "/mnt/d/ENV/_wsl/android-ndk-r27c";
		var Runtime = GetEnv("ANDROID_RUNTIME_IDENTIFIER") ?? "android-arm64";
		var Artifacts = GetEnv("NATIVEAOT_ARTIFACTS_PATH")
			??(GetEnv("HOME")
			??Environment.GetFolderPath(Environment.SpecialFolder.UserProfile))
			/"ngan.dict-nativeaot-artifacts"
		;

		// 不要從命令列傳全域 PublishAot：這個專用開關只由 Ngan.Dict.Android.csproj 消費。
		Cd(ProjectDir);
		await Exe("dotnet", [
			"publish", Project, "-c", "Release", "-r", Runtime,
			"--artifacts-path", Artifacts,
			"-p:Ngan.DictAndroidNativeAot=true",
			$"-p:AndroidSdkDirectory={Sdk}",
			$"-p:AndroidNdkDirectory={Ndk}",
			"-p:AllowMissingPrunePackageData=true",
			"-p:UseSharedCompilation=false",
			"-nodeReuse:false",
		], Ct);
		await Echo("NativeAOT publish completed: " + Artifacts, Ct);
	}
}
