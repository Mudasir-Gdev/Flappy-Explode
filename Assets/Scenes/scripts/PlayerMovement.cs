using Unity.Android.Gradle.Manifest;
using UnityEngine;

public class PlayerMovement : MonoBehaviour
{

    [SerializeField] ParticleSystem explosionVfx;
  

    public float jumpForce = 10f;
    public float forwardForce = 1;
    //public float gravity= 4.5f;

    bool started = false;
    public Rigidbody rb;
    void Start()
    {
        //gm= FindAnyObjectByType<GameManager>();
        
    }

    private void Update()
    {
        if (Input.GetMouseButtonDown(0) && !started)
        {
            GameManager.instance.Play();
            started = true;
        }
    }
    void FixedUpdate()
    {
        if (Input.GetMouseButtonDown(0) && !GameManager.instance.stop && transform.position.y<5.5f)
        {
            

            rb.AddForce(new Vector3(forwardForce,jumpForce ,0f)* Time.deltaTime  , ForceMode.Impulse);
            rb.linearVelocity = Vector3.right*forwardForce * Time.deltaTime ;

        }
        //transform.Translate(Vector3.down * gravity * Time.deltaTime);
    }
    private void OnCollisionEnter(Collision collision)
    {
         if (collision.gameObject.CompareTag("ground"))
        {
            Debug.Log(" Bhrumm!");
            explosionVfx.Play();
            GameManager.instance.gameOver();
            Destroy(this.gameObject
                , 2f);
        }
    }
}
