#if UNITY_EDITOR
using UnityEditor;
#endif
using UnityEngine;

public class Path : MonoBehaviour
{
    public GameObject[] Waypoints;

    public int PointsCount => Waypoints != null ? Waypoints.Length : 0;

    public Vector3 GetPosition(int index)
    {
        if (Waypoints != null && index >= 0 && index < Waypoints.Length && Waypoints[index] != null)
        {
            return Waypoints[index].transform.position;
        }
        return transform.position;
    }

    private void OnDrawGizmos()
    {
        if (Waypoints == null || Waypoints.Length == 0) return;

        for (int i = 0; i < Waypoints.Length; i++)
        {
            if (Waypoints[i] == null) continue;

#if UNITY_EDITOR
            GUIStyle style = new GUIStyle();
            style.normal.textColor = Color.white;
            style.alignment = TextAnchor.MiddleCenter;
            Handles.Label(Waypoints[i].transform.position + Vector3.up * 0.7f, Waypoints[i].name, style);
#endif

            if (i < Waypoints.Length - 1 && Waypoints[i + 1] != null)
            {
                Gizmos.color = Color.gray;
                Gizmos.DrawLine(Waypoints[i].transform.position, Waypoints[i + 1].transform.position);
            }
        }
    }
}