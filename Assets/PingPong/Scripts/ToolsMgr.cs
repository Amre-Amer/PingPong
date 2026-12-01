using UnityEditor.AdaptivePerformance.Editor;
using UnityEngine;

public class ToolsMgr : MonoBehaviour
{
    public GlobalsMgr g;

    public void Collisions()
    {
        for(int n = 0; n < g.objects.Count; n++)
        {
            ObjectMgr objA = g.objects[n];
            if (objA.IsDot())
            {                
                CollisionObjAObjects(n);
            }
            MoveObj(n);
        }
    }

    void CollisionObjAObjects(int n)
    {
        ObjectMgr objA = g.objects[n];
        for(int nn = n + 1; nn < g.objects.Count; nn++)
        {
            ObjectMgr objB = g.objects[nn];
            if (objB.IsDot() || objB.IsLine())
            {
                CollisionObjAObjB(objA, objB);
                if (g.ynPause) return;
            }
        }
    }

    void CollisionObjAObjB(ObjectMgr objA, ObjectMgr objB)
    {
        // Debug.Log(objA.name + " <-> " + objB.name + "\n");
        float limit = objA.GetDist() + objB.GetDist();
        (float dist, Vector2 posInt) = GetDistObjects(objA, objB);        
        float diff = dist - limit;
        float distMoved = g.speedDots * Time.deltaTime;
        if (diff < distMoved)
        {
            Vector3 adj = (objB.transform.position - objA.transform.position).normalized * diff;
            objA.transform.position += adj;
            if (objA.IsDot() && objB.IsDot())
            {
                // dot dot
                SwapYaw(objA, objB);
            } else
            {
                if (objA.IsDot() && objB.IsLine())
                {
                    // dot line
                    BounceDotLine(objA, objB, posInt);
                }
            }
        }
    }

    void BounceDotLine(ObjectMgr dot, ObjectMgr line, Vector3 posInt)
    {
        Vector3 pos = dot.transform.position;
        float angInt = GetAng(posInt, pos);
        float angPos = NormalizeAng(dot.GetYaw());
        float angDiff = GetAngDiff(angInt, angPos);
        angPos = angPos + angDiff;
        dot.SetYaw(angPos);
        // g.ynPause = true;         
    }

    float GetAng(Vector3 posA, Vector3 posB)
    {
        float dx = posB.x - posA.x;
        float dz = posB.z - posA.z;
        float ang = Mathf.Atan2(dz, dx) * Mathf.Rad2Deg;
        return NormalizeAng(ang + 90);
    }

    float GetAngDiff(float angA, float angB)
    {        
        float angDiff = angB - angA;
        return NormalizeAng(angDiff);
    }

    float NormalizeAng(float ang)
    {
        if (ang < -180) ang += 360;
        if (ang > 180) ang -= 360;
        return ang;
    }

    (float, Vector3) GetDistObjects(ObjectMgr objA, ObjectMgr objB)
    {
        float dist = -1;
        Vector3 posInt = Vector3.negativeInfinity;
        if (objA.IsDot() && objB.IsDot())
        {
            // dot dot
            dist = Vector3.Distance(objA.transform.position, objB.transform.position);        
        } else
        {
            ObjectMgr objLine = null;
            ObjectMgr objDot = null;
            if (objA.IsDot() && objB.IsLine())
            {
                objLine = objB;
                objDot = objA;
                // Debug.Log("dot line\n");
            }
            if (objA.IsLine() && objB.IsDot())
            {
                objLine = objA;
                objDot = objB;
                Debug.Log("line dot\n");
            }
            // dot line
            (Vector3 posA, Vector3 posB) = objLine.GetPosAPosB();
            Vector3 pos = objDot.transform.position;
            posInt = CalcIntLineDot(posA, posB, pos);
            dist = Vector3.Distance(posInt, pos);
            // if (objLine.name == "line_9" && objDot.name == "dot_0")
            // {
            //     Vector3 posRad = pos + (posInt - pos).normalized * g.diameterDots / 2;
            //     // g.toolsMgr.AddMarker(pos, "pos");
            //     // g.toolsMgr.AddMarker(posA, "posA");
            //     // g.toolsMgr.AddMarker(posB, "posB");
            //     // g.toolsMgr.AddMarker(posInt, "int");
            //     // g.toolsMgr.AddMarkerLine(posInt, posRad);
            //     // g.ynPause = true;
            // }
        }
        return (dist, posInt);
    }

    public Vector3 CalcIntLineDot(Vector3 posA, Vector3 posB, Vector3 pos)
    {
        float da = Vector3.Distance(pos, posA);
        float db = Vector3.Distance(pos, posB);
        float dab = Vector3.Distance(posA, posB);
        float a = (dab * dab + da * da - db * db) / (2 * dab);
        float mx = posB.x - posA.x;
        float mz = posB.z - posA.z;        
        float x = posA.x + mx * a / dab;
        float z = posA.z + mz * a / dab;
        Vector3 posInt = new(x, 0, z);
        // g.toolsMgr.AddMarker(posInt, "int");
        // g.ynPause = true;
        return posInt;
    }

    void SwapYaw(ObjectMgr objA, ObjectMgr objB)
    {
        float yawA = objA.GetYaw();
        objA.SetYaw(objB.GetYaw());
        objB.SetYaw(yawA);
    }

    void MoveObj(int n)
    {
        ObjectMgr obj = g.objects[n];
        obj.Move();
    }

    public void AddDots()
    {
        AddDot();
        AddDot();
        ObjectMgr dot0 = g.objects[0];
        ObjectMgr dot1 = g.objects[1];

        dot0.transform.position = new(-15, 0, 0);
        g.toolsMgr.SetYaw(dot0.gameObject, 95);

        dot1.transform.position = new(15, 0, 0);
        g.toolsMgr.SetYaw(dot1.gameObject, -90);
    }

    void AddDot()
    {
        float rad = g.radiusCircle / 2;
        DotMgr dot = Instantiate(g.prefabDot, g.parentDots.transform);
        float x = Random.Range(-rad, rad);
        float z = Random.Range(-rad, rad);
        Vector3 pos = new(x, 0, z);
        float yaw =  Random.Range(0, 360);
        dot.Init(pos, yaw, g, "dot_" + g.objects.Count);
        g.objects.Add(dot);
    }

    public void SetYaw(GameObject go, float yaw)
    {
        Vector3 eul = go.transform.eulerAngles;
        eul.y = yaw;
        go.transform.eulerAngles = eul;
    }

    public void AddLines()
    {
        Vector3 posLast = Vector3.zero;
        for(float ang = -g.deltaCircle; ang < 360; ang += g.deltaCircle)
        {
            float x = g.radiusCircle * Mathf.Cos(ang * Mathf.Deg2Rad);
            float y = 0;
            float z = g.radiusCircle * Mathf.Sin(ang * Mathf.Deg2Rad);
            Vector3 pos = new(x, y, z);
            if (ang >= 0)
            {
                AddLine(posLast, pos);
            }
            posLast = pos;
        }
    }

    void AddLine(Vector3 posA, Vector3 posB)
    {
        LineMgr line = Instantiate(g.prefabLine, g.parentLines.transform);
        line.Init(posA, posB, g.widthLines, g, "line_" + g.objects.Count);
        g.objects.Add(line);
    }

    public void AddMarker(Vector3 pos, string nam)
    {
        GameObject go = GameObject.CreatePrimitive(PrimitiveType.Sphere);
        go.name = "marker_" + nam;
        go.transform.position = pos;
        go.transform.localScale = Vector3.one * 1f;
    }

    public void AddMarkerLine(Vector3 posA, Vector3 posB)
    {
        GameObject go = GameObject.CreatePrimitive(PrimitiveType.Cube);
        go.name = "marker_line";
        Vector3 mid = (posA + posB) / 2;
        go.transform.position = mid;
        float dist = Vector3.Distance(posA, posB);
        float w = dist / 10;
        Vector3 sca = new(w, w, dist);
        transform.position = mid;
        go.transform.position = mid;
        go.transform.LookAt(posB);
        go.transform.localScale = sca;

    }
}
