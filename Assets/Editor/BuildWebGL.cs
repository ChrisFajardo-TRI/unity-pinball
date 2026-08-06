using UnityEditor;
using UnityEngine;

public static class BuildWebGL
{
    public static void Build()
    {
        PlayerSettings.WebGL.compressionFormat = WebGLCompressionFormat.Gzip;
        // GitHub Pages serves .gz without Content-Encoding; fallback decompresses in JS.
        PlayerSettings.WebGL.decompressionFallback = true;
        PlayerSettings.runInBackground = true;
        var scenes = new[] { "Assets/Scenes/MainMenu.unity", "Assets/Scenes/SampleScene.unity" };
        var report = BuildPipeline.BuildPlayer(scenes, "docs", BuildTarget.WebGL, BuildOptions.None);
        if (report.summary.result != UnityEditor.Build.Reporting.BuildResult.Succeeded)
            throw new System.Exception("WebGL build failed");
    }
}
