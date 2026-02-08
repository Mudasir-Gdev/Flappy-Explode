
using UnityEngine;

public class ringGoal : MonoBehaviour
{
    [SerializeField] private TimeManager t;
    int TExtra ;
    private void OnTriggerEnter(Collider other)
    {
      
        if (other.gameObject.CompareTag("ball"))
        {
            Debug.Log("Goal");
            TExtra = Random.Range(2,6);
            Debug.Log("TExtra :"+TExtra );
            t.AddTime(TExtra);
            GameManager.instance.scoreUp = true;
        }
    }
}
