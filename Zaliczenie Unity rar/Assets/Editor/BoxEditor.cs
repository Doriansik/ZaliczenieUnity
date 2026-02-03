#if UNITY_EDITOR
using UnityEditor;
using UnityEngine;

[CustomEditor(typeof(Box))]
public class BoxEditor : Editor
{
    public override void OnInspectorGUI()
    {
        DrawDefaultInspector();

        GUILayout.Space(10);
        GUILayout.Label("Debug Actions", EditorStyles.boldLabel);

        Box box = (Box)target;

        if (GUILayout.Button("Explode Box"))
        {
            box.Explosion();
        }

        if (GUILayout.Button("Spawn Heal Particle"))
        {
            box.SpawnHealParticle();
        }
        GUILayout.Space(5);
        if (GUILayout.Button("Kill Box"))
        {
            DestroyImmediate(box.gameObject);
        }

    }
}
#endif
