using System.Collections.Generic;
using UnityEngine;

public class GlobalsMgr : MonoBehaviour
{
    public ToolsMgr toolsMgr;
    public List<ObjectMgr> objects = new();
    public LineMgr prefabLine;
    public DotMgr prefabDot;
    public GameObject parentLines;
    public GameObject parentDots;
    public float widthLines;
    public float diameterDots;
    public float speedDots;
    public float deltaCircle;
    public float radiusCircle;
    public bool ynPause;

    void Awake()
    {
        widthLines = 2;
        diameterDots = 5;
        speedDots = 5; // 4f;
        deltaCircle = 30;
        radiusCircle = 20;
    }
}

public enum ObjectType
{
    dot,
    line
}
