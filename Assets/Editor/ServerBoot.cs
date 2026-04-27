using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

public static class ServerBoot {
    public static void StartServer() {
        // Cria a cena e já a define como ativa
        EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
        
        // Cria o servidor
        GameObject serverObj = new GameObject("HttpServer");
        serverObj.AddComponent<SimpleHttpServer>();
        
        // Salva para evitar diálogos de erro
        EditorSceneManager.SaveScene(EditorSceneManager.GetActiveScene(), "Assets/Scenes/SampleScene.unity");
        
        // Dá o Play
        EditorApplication.isPlaying = true;
        
        Debug.Log(">>> MODO PLAY ATIVADO COM SUCESSO <<<");
    }
}
