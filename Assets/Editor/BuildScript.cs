using UnityEditor;
using System.Linq;

public static class BuildScript {
    public static void PerformBuild() {
        string[] defaultScenes = { "Assets/Scenes/SampleScene.unity" };
        
        BuildPlayerOptions buildPlayerOptions = new BuildPlayerOptions();
        buildPlayerOptions.scenes = defaultScenes;
        buildPlayerOptions.locationPathName = "Builds/Linux/MeuServidorUnity.x86_64";
        buildPlayerOptions.target = BuildTarget.StandaloneLinux64;
        buildPlayerOptions.options = BuildOptions.None;

        BuildPipeline.BuildPlayer(buildPlayerOptions);
    }
}
