using System;
using System.Collections;
using UnityEngine;

public class TimeManager : MonoBehaviour
{
    
    [SerializeField]private int defaultT =30;
    public float currentT;
    void Start()
    {
        currentT = defaultT;
    }
    private void FixedUpdate()
    {
        if(!GameManager.instance.stop)
            currentT -= Time.deltaTime;
        if(currentT <= 0)
        {
            GameManager.instance.stop = true;
        }

    }
    public void AddTime(int time)
    {
        currentT += time;
    }
}
