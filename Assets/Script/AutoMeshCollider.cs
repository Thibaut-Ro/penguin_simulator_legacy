using UnityEngine;

public class AutoMeshCollider : MonoBehaviour
{
    void Awake()
    {
        foreach (MeshFilter mf in GetComponentsInChildren<MeshFilter>(true))
        {
            if (mf.GetComponent<MeshCollider>() == null)
            {
                MeshCollider mc = mf.gameObject.AddComponent<MeshCollider>();
                mc.sharedMesh = mf.sharedMesh;
            }
        }
    }
}