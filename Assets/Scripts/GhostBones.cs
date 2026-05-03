using UnityEngine;
using System.Collections.Generic;

public class GhostBones : MonoBehaviour
{
    public GameObject source;
    public GameObject boneRoot;

    Transform[] sourceBones;
    Transform[] MyBones;

    void Start(){
        if(source && boneRoot){
            InitializeBones();
        }
    }

    public void InitializeBones(){
        Dictionary<string, Transform> sourceMap = new Dictionary<string, Transform>();
        foreach(Transform t in source.GetComponentsInChildren<Transform>())
            sourceMap[t.name] = t;

        List<Transform> srcList = new List<Transform>();
        List<Transform> dstList = new List<Transform>();

        foreach(Transform t in boneRoot.GetComponentsInChildren<Transform>()){
            if(sourceMap.TryGetValue(t.name, out Transform match)){
                dstList.Add(t);
                srcList.Add(match);
            }
        }

        MyBones = dstList.ToArray();
        sourceBones = srcList.ToArray();
    }

    public void CopyPose(){
        for(int i = 0; i < MyBones.Length; i++){
            MyBones[i].position = sourceBones[i].position;
            MyBones[i].rotation = sourceBones[i].rotation;
            MyBones[i].localScale = sourceBones[i].localScale;
        }
    }
}
