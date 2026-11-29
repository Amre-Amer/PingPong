using UnityEngine;

public class PingPongMgr : MonoBehaviour
{
    public GlobalsMgr g;

    void Start()
    {
        // g.ynPause = true;
        // Vector3 posA = new(-1, 0, -1);
        // g.toolsMgr.AddMarker(posA, "posA");
        // Vector3 posB = new(1, 0, 1);
        // g.toolsMgr.AddMarker(posB, "posB");
        // Vector3 pos = new(1, 0, 0);
        // g.toolsMgr.AddMarker(pos, "pos");
        // g.toolsMgr.CalcIntLineDot(posA, posB, pos);
        // return;
        g.toolsMgr.AddDots();
        g.toolsMgr.AddLines();
    }

    void Update()
    {
        if (g.ynPause) return;
        g.toolsMgr.Collisions();
    }
}
