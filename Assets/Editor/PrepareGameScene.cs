using UnityEditor;
using UnityEditor.Build;
using UnityEditor.Build.Reporting;
using UnityEditor.SceneManagement;
using UnityEngine;
using System.IO;
public class PrepareGameScene : IPreprocessBuildWithReport
{
    public int callbackOrder=>-1000;
    public void OnPreprocessBuild(BuildReport report){CreateScene();}
    [MenuItem("3D Hayatta Kalma/Create Main Scene")]
    public static void CreateScene()
    {
        if(!Directory.Exists("Assets/Scenes"))Directory.CreateDirectory("Assets/Scenes");
        var scene=EditorSceneManager.NewScene(NewSceneSetup.EmptyScene,NewSceneMode.Single);
        var root=new GameObject("Game Bootstrap");root.AddComponent<SurvivalGameBootstrap>();
        EditorSceneManager.SaveScene(scene,"Assets/Scenes/Main.unity");
        EditorBuildSettings.scenes=new[]{new EditorBuildSettingsScene("Assets/Scenes/Main.unity",true)};
        PlayerSettings.productName="3D Hayatta Kalma";PlayerSettings.companyName="Axo Games";
        PlayerSettings.defaultInterfaceOrientation=UIOrientation.LandscapeLeft;
        PlayerSettings.SetApplicationIdentifier(BuildTargetGroup.Android,"com.axogames.hayattakalma");
        AssetDatabase.SaveAssets();
    }
}