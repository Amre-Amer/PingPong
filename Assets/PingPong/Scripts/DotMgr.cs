using UnityEngine;

public class DotMgr : ObjectMgr
{
    public GlobalsMgr g;
    public GameObject body;

    public void Init(Vector3 pos, float yaw, GlobalsMgr g0, string nam)
    {
        objectType = ObjectType.dot;
        g = g0;
        name = nam;
        transform.position = pos;        
        body.transform.localScale = Vector3.one * g.diameterDots;
        g.toolsMgr.SetYaw(gameObject, yaw);
    }

    public override float GetDist()
    {
        return g.diameterDots / 2;    
    }

    public override void Move()
    {
        transform.Translate(0, 0, g.speedDots * Time.deltaTime);
    }

    public override void SetYaw(float yaw)
    {
        g.toolsMgr.SetYaw(gameObject, yaw);        
    }

    public override float GetYaw()
    {
        return transform.eulerAngles.y;
    }

    public override float GetWidth()
    {
        return -1;
    }

    public override (Vector3, Vector3) GetPosAPosB()
    {
        return(Vector3.zero, Vector3.zero);
    }
}
