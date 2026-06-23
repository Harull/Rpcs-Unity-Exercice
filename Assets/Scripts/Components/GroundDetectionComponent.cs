using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GroundDetectionComponent : MonoBehaviour
{
    [SerializeField] Vector3 boxExtent = Vector3.one;
    [SerializeField] Vector3 positionOffset;
    [SerializeField] LayerMask groundLayer;
    [SerializeField] bool showDebugs = true;

    public bool CheckIsGrounded()
    {
        Vector3 _center = transform.position + (transform.up * positionOffset.y + transform.right * positionOffset.x + transform.forward * positionOffset.z);
        Collider[] colliders = Physics.OverlapBox(_center, boxExtent / 2f, Quaternion.LookRotation(transform.forward), groundLayer);
        return colliders.Length > 0;
    }

    public void OnDrawGizmos()
    {
        if (!showDebugs) return;
        Gizmos.color = Color.magenta;
        Vector3 _center = transform.position + (transform.up * positionOffset.y + transform.right * positionOffset.x + transform.forward * positionOffset.z);
        Gizmos.matrix = Matrix4x4.TRS(_center, Quaternion.LookRotation(transform.forward), Vector3.one);
        Gizmos.DrawCube(Vector3.zero, boxExtent);
    }
}
