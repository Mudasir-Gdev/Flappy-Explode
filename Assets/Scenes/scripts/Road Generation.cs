using UnityEngine;

public class RoadGeneration : MonoBehaviour
{
      
    public GameObject[] road;
    private int a=1;

    private void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.CompareTag("ball"))
        {
            transform.Translate(new Vector3(15f, 0, 0));
            if (a == 0)
            {
                road[a].transform.Translate(new Vector3(30, 0, 0));
                a = 1;
            }
            else
            {
                road[a].transform.Translate(new Vector3(30, 0, 0));
                a = 0;
            }
        }
        
    
    }
    
}
