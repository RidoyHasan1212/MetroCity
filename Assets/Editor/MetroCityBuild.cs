#if UNITY_EDITOR
using UnityEditor;
using UnityEditor.Build.Reporting;
using UnityEngine;
using System.IO;

public static class MetroCityBuild
{
    public static void Build()
    {
        string type = "APK";
        var args = System.Environment.GetCommandLineArgs();
        for (int i=0;i<args.Length-1;i++) if (args[i]=="-metroBuildType") type=args[i+1].ToUpperInvariant();

        Directory.CreateDirectory("build/Android");
        if (!File.Exists("Assets/Scenes/MetroCity_Demo.unity"))
            MetroCitySetup.CreateDemoScene();
        EditorUserBuildSettings.SwitchActiveBuildTarget(BuildTargetGroup.Android, BuildTarget.Android);
        PlayerSettings.companyName = "Ridoy Hasan";
        PlayerSettings.productName = "Metro City";
        PlayerSettings.SetApplicationIdentifier(BuildTargetGroup.Android, "com.ridoyhasan.metrocity");
        PlayerSettings.Android.minSdkVersion = AndroidSdkVersions.AndroidApiLevel26;
        PlayerSettings.Android.targetArchitectures = AndroidArchitecture.ARM64;
        EditorUserBuildSettings.buildAppBundle = type == "AAB";

        string ext = type == "AAB" ? ".aab" : ".apk";
        var scenes = new[] { "Assets/Scenes/MetroCity_Demo.unity" };
        var options = new BuildPlayerOptions {
            scenes = scenes,
            locationPathName = "build/Android/MetroCity" + ext,
            target = BuildTarget.Android,
            options = BuildOptions.None
        };
        BuildReport report = BuildPipeline.BuildPlayer(options);
        if (report.summary.result != BuildResult.Succeeded)
            throw new System.Exception("Metro City build failed: " + report.summary.result);
    }
}
#endif
