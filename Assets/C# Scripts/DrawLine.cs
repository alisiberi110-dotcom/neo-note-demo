using UnityEngine;

public class DrawLine : MonoBehaviour
{
    public Vector3[] points;

    private void OnDrawGizmos()
    {
        if (points != null || points.Length < 3)
            return;


        Gizmos.color = Color.red;
        Gizmos.DrawLineStrip(points, true);
    }
}
