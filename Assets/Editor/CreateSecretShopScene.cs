using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

public static class CreateSecretShopScene
{
    [MenuItem("The Secret Shop/Create Editable Scene")]
    public static void Create()
    {
        EnsureTag("Ledger");
        EnsureTag("BackDoor");
        EnsureTag("Item");
        EnsureTag("Counter");
        var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
        var root = new GameObject("The Secret Shop");
        var game = root.AddComponent<SecretShopGame>();
        game.BuildEnvironmentForScene();
        EditorSceneManager.SaveScene(scene, "Assets/Scenes/SecretShop.unity");
        EditorBuildSettings.scenes = new[] { new EditorBuildSettingsScene("Assets/Scenes/SecretShop.unity", true) };
        Selection.activeGameObject = root;
        Debug.Log("Created an editable scene at Assets/Scenes/SecretShop.unity. Expand Environment in the Hierarchy to move its objects.");
    }

    [MenuItem("The Secret Shop/Rebuild Editable Environment")]
    public static void RebuildEditableEnvironment()
    {
        EnsureTag("Ledger");
        EnsureTag("BackDoor");
        EnsureTag("Item");
        EnsureTag("Counter");
        var game = Object.FindFirstObjectByType<SecretShopGame>();
        if (game == null)
        {
            Debug.LogError("Open SecretShop.unity first, then run The Secret Shop/Rebuild Editable Environment.");
            return;
        }
        game.BuildEnvironmentForScene();
        EditorSceneManager.MarkSceneDirty(SceneManager.GetActiveScene());
        Selection.activeGameObject = game.gameObject;
        Debug.Log("Rebuilt the editable Environment hierarchy. Save the scene to keep it.");
    }

    [MenuItem("The Secret Shop/Expand Storeroom Layout")]
    public static void ExpandStoreroomLayout()
    {
        var game = Object.FindFirstObjectByType<SecretShopGame>();
        if (game == null)
        {
            Debug.LogError("Open SecretShop.unity first, then run The Secret Shop/Expand Storeroom Layout.");
            return;
        }
        game.ExpandStoreroomLayout();
        EditorSceneManager.MarkSceneDirty(SceneManager.GetActiveScene());
        Selection.activeGameObject = game.gameObject;
        Debug.Log("Expanded the storeroom and repositioned the shelving. Save the scene to keep it.");
    }

    [MenuItem("The Secret Shop/Expand Black Market Storage")]
    public static void ExpandBlackMarketStorage()
    {
        var game = Object.FindFirstObjectByType<SecretShopGame>();
        if (game == null)
        {
            Debug.LogError("Open SecretShop.unity first, then run The Secret Shop/Expand Black Market Storage.");
            return;
        }
        game.ExpandBlackMarketStorage();
        EditorSceneManager.MarkSceneDirty(SceneManager.GetActiveScene());
        Selection.activeGameObject = game.gameObject;
        Debug.Log("Expanded the black market storage and repositioned its shelves and crates. Save the scene to keep it.");
    }

    public static void ExpandBlackMarketStorageInSavedScene()
    {
        const string scenePath = "Assets/Scenes/SecretShop.unity";
        var scene = EditorSceneManager.OpenScene(scenePath, OpenSceneMode.Single);
        var game = Object.FindFirstObjectByType<SecretShopGame>();
        if (game == null) throw new System.InvalidOperationException("SecretShopGame was not found in SecretShop.unity.");
        game.ExpandBlackMarketStorage();
        EditorSceneManager.MarkSceneDirty(scene);
        if (!EditorSceneManager.SaveScene(scene)) throw new System.InvalidOperationException("Could not save SecretShop.unity.");
        Debug.Log("Expanded and saved the black market storage in SecretShop.unity.");
    }

    private static void EnsureTag(string tag)
    {
        var manager = new SerializedObject(AssetDatabase.LoadAllAssetsAtPath("ProjectSettings/TagManager.asset")[0]);
        var tags = manager.FindProperty("tags");
        for (int i = 0; i < tags.arraySize; i++) if (tags.GetArrayElementAtIndex(i).stringValue == tag) return;
        tags.InsertArrayElementAtIndex(tags.arraySize);
        tags.GetArrayElementAtIndex(tags.arraySize - 1).stringValue = tag;
        manager.ApplyModifiedProperties();
    }
}
