using System.IO.Compression;
using UnityEditor;
using UnityEngine;

public class ToolsMgr : MonoBehaviour
{
    public GlobalsMgr g;

    public void Collisions()
    {
        for(int n = 0; n < g.objects.Count; n++)
        {
            ObjectMgr objA = g.objects[n];
            for(int nn = n + 1; nn < g.objects.Count; nn++)
            {
                ObjectMgr objB = g.objects[nn];
                CollisionObjAObjB(objA, objB);
                if (g.ynPause) return;
            }
            MoveObj(objA);
        }
    }

    void CollisionObjAObjB(ObjectMgr objA, ObjectMgr objB)
    {
        float limit = objA.GetDist() + objB.GetDist();
        float dist = GetDistObjects(objA, objB);        
        float diff = dist - limit;
        float distMoved = g.speedDots * Time.deltaTime;
        if (diff < distMoved)
        {
            Vector3 adj = (objB.transform.position - objA.transform.position).normalized * diff;
            objA.transform.position += adj;
            if (AreObjectsSame(objA, objB))
            {
                // dot dot
                SwapYaw(objA, objB);
            } else
            {
                // dot line
                g.ynPause = true;  
            }
            // g.ynPause = true;
        }
    }

    bool AreObjectsSame(ObjectMgr objA, ObjectMgr objB)
    {
        if (objA.GetObjectType() == objB.GetObjectType())
        {
            return true;
        } else
        {
            return false;
        }
    }

    ObjectMgr SelectLine(ObjectMgr objA, ObjectMgr objB)
    {
        if (objA.IsLine())
        {
            return objA;
        } else
        {
            return objB;
        }
    }

    ObjectMgr SelectDot(ObjectMgr objA, ObjectMgr objB)
    {
        if (objA.IsLine())
        {
            return objB;
        } else
        {
            return objA;
        }
    }

    float GetDistObjects(ObjectMgr objA, ObjectMgr objB)
    {
        float dist = -1;
        if (AreObjectsSame(objA, objB))
        {
            // dot dot
            dist = Vector3.Distance(objA.transform.position, objB.transform.position);        
        } else
        {
            // dot line
            ObjectMgr objLine = SelectLine(objA, objB);
            ObjectMgr objDot = SelectDot(objA, objB);
            (Vector3 posA, Vector3 posB) = objLine.GetPosAPosB();
            Vector3 pos = objDot.transform.position;
            Vector3 posInt = CalcIntLineDot(posA, posB, pos);
            dist = Vector3.Distance(posInt, pos);
        }
        return dist;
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
        g.toolsMgr.AddMarker(posInt, "int");
        g.ynPause = true;
        return posInt;
    }

    void SwapYaw(ObjectMgr objA, ObjectMgr objB)
    {
        float yawA = objA.GetYaw();
        objA.SetYaw(objB.GetYaw());
        objB.SetYaw(yawA);
    }

    void MoveObj(ObjectMgr obj)
    {
        obj.Move();
    }

    public void AddDots()
    {
        AddDot();
        AddDot();
        ObjectMgr dot0 = g.objects[0];
        ObjectMgr dot1 = g.objects[1];

        dot0.transform.position = new(-20, 0, 0);
        g.toolsMgr.SetYaw(dot0.gameObject, 90);

        dot1.transform.position = new(20, 0, 0);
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
        go.transform.localScale = Vector3.one * .25f;
    }
}
