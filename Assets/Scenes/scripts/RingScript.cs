using Unity.VisualScripting;
using UnityEngine;

public class RingScript : MonoBehaviour
{
    [SerializeField]private Transform playerPos;
    
    [SerializeField]private float speed = 4f;
    [SerializeField]private float MinX = 11f;
    [SerializeField]private float MaxX = 16f;
    //[SerializeField]private float MinY = 10f;
    //[SerializeField]private float MaxY = 10f;

    public bool repos;
    void Update()
    {
        if(!GameManager.instance.stop)
            transform.Translate(Vector3.left * speed * Time.deltaTime)  ;
        float d = playerPos.position.x-transform.position.x;
        if(d<8)
            repos = true;

        //Debug.Log("D : "+d);
        if (d >= 8 && repos)
        {
            //Debug.Log("Repositing");
            reposition ();
            repos = false;
        }
    }
    void reposition()
    {
        float x = Random.Range(MinX, MaxX);
        float y = Random.Range(1,4);

        float rotX = Random.Range (10, -10);
        transform.position = new Vector3(playerPos.position.x+x,y,0) ;
        transform.rotation = Quaternion.Euler(-90,0,0);
       
    }
    //private void OnTriggerEnter(Collider other)
    //{
    //    Debug.Log(playerPos.transform.position);
    //    //    if (other.gameObject.CompareTag("ball"))
    //    //    {
    //    //        //enable it for destroy/reposittion
    //    //        //reposition is a method called when it is at a specific magnitude distance from ball.
    //    //        //
    //    //    }
    //}

}
