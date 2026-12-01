using UnityEngine;

public class LineMgr : ObjectMgr
{
    public GlobalsMgr g;
    public GameObject body;
    Vector3 posA;
    Vector3 posB;
    float width;

    public void Init(Vector3 posA0, Vector3 posB0, float width0, GlobalsMgr g0, string nam)
    {
        posA = posA0;
        posB = posB0;
        width = width0;
        objectType = ObjectType.line;
        g = g0;
        name = nam;
        float length = Vector3.Distance(posA, posB);
        Vector3 sca = new(width, width, length);
        Vector3 mid = (posA + posB) / 2;
        transform.position = mid;
        body.transform.position = mid;
        body.transform.LookAt(posB);
        body.transform.localScale = sca;

        Vector3 delta = mid.normalized * g.widthLines / 2;
        transform.position += delta;
    }

    public override float GetWidth()
    {
        return width;
    }

    public override (Vector3, Vector3) GetPosAPosB()
    {
        return(posA, posB);
    }

    public override float GetDist()
    {
        return 0; //g.widthLines / 2;    
    }

    public override void Move()
    {
        
    }

    public override void SetYaw(float yaw)
    {
        
    }

    public override float GetYaw()
    {
        return transform.eulerAngles.y;
    }
}
