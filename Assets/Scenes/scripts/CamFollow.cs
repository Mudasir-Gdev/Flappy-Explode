using UnityEditor.AnimatedValues;
using UnityEngine;

public class CamFollow : MonoBehaviour
{
    public Transform playerPos;
    public Vector3 posOffset;
    void Start()
    {
        
    }

 
    void LateUpdate()
    {

        transform.position =new Vector3(playerPos.position.x,0,-0)+ posOffset;
    }
}
