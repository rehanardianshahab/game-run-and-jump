using System.Collections;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

[CustomEditor(typeof(PointsManagerScript))]
public class PointEditor : Editor
{
    PointsManagerScript PointsManagerScript => target as PointsManagerScript;
    public List<Vector3> ListPosition => PointsManagerScript.ListPosition;
    public GameObject Prefab => PointsManagerScript.prefab;
    private void OnSceneGUI()
    {
        Handles.color = Color.cyan;
        for (int i = 0; i < ListPosition.Count; i++)
        {
            EditorGUI.BeginChangeCheck();
            Vector3 currentWaypointPoint = PointsManagerScript.CurrentPosition + ListPosition[i];
            Vector3 newWaypointPoint = Handles.FreeMoveHandle(currentWaypointPoint,
            0.7f, new Vector3(0.3f, 0.3f, 0.3f), Handles.SphereHandleCap);
            
            GUIStyle textStyle = new GUIStyle();
            textStyle.fontStyle = FontStyle.Bold;
            textStyle.fontSize = 16;
            textStyle.normal.textColor = Color.cyan;
            Vector3 textAligment = Vector3.down * 0.35f + Vector3.right * 0.35f;
            Handles.Label(PointsManagerScript.CurrentPosition + ListPosition[i] + textAligment, $"{i + 1}", textStyle);

            EditorGUI.EndChangeCheck();
            if (EditorGUI.EndChangeCheck())
            {
                Undo.RecordObject(target, "Free Move Handle");
                ListPosition[i] = newWaypointPoint - PointsManagerScript.CurrentPosition;
            }
        }
    }
}
