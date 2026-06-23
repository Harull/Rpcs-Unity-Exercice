using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEditor;
using UnityEngine;

public class PlayerStart : MonoBehaviour
{
    private void OnDrawGizmos()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawSphere(transform.position, 0.2f);

        #if UNITY_EDITOR
        GUIStyle _style = new GUIStyle();
        _style.alignment = TextAnchor.MiddleCenter;
        _style.fontSize = 16;
        _style.fontStyle = FontStyle.Bold;
        Handles.Label(transform.position + Vector3.up, "SPAWN POSITION", _style);

        Handles.ArrowHandleCap(0, transform.position, transform.rotation, 1f, EventType.Repaint);
        #endif
    }
}
