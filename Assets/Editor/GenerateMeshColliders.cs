using UnityEngine;
using UnityEditor;
using UnityEditor.SceneManagement; // pour MarkSceneDirty

public class GenerateMeshColliders : EditorWindow
{
    [MenuItem("Tools/Generate MeshColliders")]
    static void Generate()
    {
        GameObject selected = Selection.activeGameObject;
        if (selected == null)
        {
            Debug.LogWarning("Select a GameObject before !");
            return;
        }

        MeshFilter[] meshFilters = selected.GetComponentsInChildren<MeshFilter>(true);
        foreach (MeshFilter mf in meshFilters)
        {
            if (mf.GetComponent<MeshCollider>() == null)
            {
                MeshCollider mc = mf.gameObject.AddComponent<MeshCollider>();
                mc.sharedMesh = mf.sharedMesh;
            }
        }

        // Marquer la scène comme modifiée pour sauvegarder
        EditorSceneManager.MarkSceneDirty(UnityEngine.SceneManagement.SceneManager.GetActiveScene());
        Debug.Log("MeshColliders added to every GameObject Hyerachy !");
    }
}