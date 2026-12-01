using UnityEngine;

public class ObjectMgr : MonoBehaviour
{
    public ObjectType objectType;

    public virtual void Move()
    {
        // Debug.Log("Move\n");        
    }

    public virtual float GetDist()
    {
        return -1;
    }

    public virtual float GetYaw()
    {
        return -1;
    }

    public virtual void SetYaw(float yaw)
    {
        
    }

    public ObjectType GetObjectType()
    {
        return objectType;
    }

    public bool IsLine()
    {
        if (objectType == ObjectType.line)
        {
            return true;
        } else
        {
            return false;
        }
    }

    public bool IsDot()
    {
        if (objectType == ObjectType.dot)
        {
            return true;
        } else
        {
            return false;
        }
    }

    public virtual float GetWidth()
    {
        return -1;
    }

    public virtual (Vector3, Vector3) GetPosAPosB()
    {
        return(Vector3.zero, Vector3.zero);
    }

}
