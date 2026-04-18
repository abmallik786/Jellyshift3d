using JetBrains.Annotations;
using System.Collections;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.SceneManagement;



public class PlayerController : MonoBehaviour
{
    
      AudioSource hitsoundsource;
    public AudioClip hitsoundclip;
  //A  float playerinitialpos = -260.582f;
    float playerendpos = -114f;
    public GameObject finishpanel;

    public float playerSpeed = 5.4f;
  //public float gamepause = 4f;
    [Header("Height Settings")]

  public float minHeight = 0.05f;
    public float maxHeight = 1.5f;
 // public float heightStep = 0.09f;

    [Header("Width Settings")]
    public float minWidth = 0.1f;
    public float maxWidth = 1.57f;
   
    public float widthStep = 0.05f;  // use as a scale unit of decrease & increase the box 
                                     // width decrease setting
    public float maxdecheight = 0.89f;
    public float mindecheight = 0.25f;

 


    [Header("Transition Settings")]
    public float morphSpeed = 4f; // smooth transition speed  with lerp 

    private Vector3 originalScale;                 
    private Vector3 targetScale;           

    [Header("color setting")]
    public Color[] colors;
    private Renderer rendering; // player cube render 
    public float timer = 0f;
  
    private int colindex = 0;
   


    void Start()
    {
       // playerinitialpos = transform.position.x;
        Time.timeScale = 1f;
        originalScale  = transform.localScale;   // store actual scale of box(player)
        targetScale    = originalScale;

        rendering = GetComponent<Renderer>();
        rendering.material.color = colors[colindex];
        hitsoundsource = GetComponent<AudioSource>();
    }
    private void Updatecolorindex()
    { 
        colindex++;   // increment every timne when timer goes up to 5 Seconds in update func
        if (colindex >= colors.Length)  // also reset the colorindex to its initial state 
        {                              // if it reaches more than colors 
            colindex = 0;
            Debug.Log("Colors length: " + colors.Length);
        }
    }
    public Vector3 rightdir()
    {
        float newX = Mathf.Clamp(targetScale.x + widthStep, minWidth,maxWidth);
        return new Vector3(newX, targetScale.y, targetScale.z);
    }
    public Vector3 leftdir()   /////////////////////////////////
    {
        float newminusx = Mathf.Clamp(transform.localScale.x - widthStep, minWidth, maxWidth);
        return new Vector3(newminusx, targetScale.y, targetScale.z);
    }                        ////////////////////
   /* public Vector3 updir()
    {
        float newY = Mathf.Clamp(transform.localScale.y + widthStep, minHeight, maxHeight);
        return new Vector3(targetScale.x, newY, targetScale.z);
    }


    public Vector3 downdir()
    {
        float newminusY = Mathf.Clamp(transform.localScale.y - widthStep, mindecheight, maxdecheight);
        return new Vector3(targetScale.x, newminusY, targetScale.z);

    }
*/


    void Update() 
    {
        Debug.Log("Z POS: " + transform.position.z);
        if (transform.position.z >= playerendpos)
        {
            Debug.Log("TELEPORT TRIGGERED!");
   //transform.position = new Vector3(transform.position.x, transform.position.y,playerinitialpos);
            finishpanel.SetActive(true);// SHOW PANEL
            Time.timeScale = 0f;
        }
        
        /// store this value in original scale 
        ///   smoothly transition from original scale value to targt values of specific axis 
        transform.localScale = Vector3.Lerp(transform.localScale,targetScale,Time.deltaTime * morphSpeed);
                  //vector3.lerp --> moving from A to b with specific speed & time 
        // Auto forward movement

        transform.Translate(Vector3.forward * Time.deltaTime * playerSpeed, Space.World);

        timer += Time.deltaTime;
        if (timer > 5f)
        {
            timer = 0f;
            Updatecolorindex();
        rendering.material.color = colors[colindex];  // incremented colors with array 
        } 
        ////////////////////////////////////////////////////////////////////////////////////
       if (Input.GetKey(KeyCode.UpArrow))
        {
            float newY = Mathf.Clamp(transform.localScale.y + widthStep, minHeight, maxHeight);
            targetScale = new Vector3(targetScale.x, newY, targetScale.z);
            /*   targetScale = updir();*/
        }
        if (Input.GetKey(KeyCode.DownArrow))
        {
            float yminus_scale = Mathf.Clamp(targetScale.y - widthStep, minHeight, maxHeight);
            targetScale = new Vector3(targetScale.x, yminus_scale, targetScale.z);
            //  targetScale = downdir();
        }
        // Width morph (Right Arrow key)
        if (Input.GetKey(KeyCode.RightArrow))  
        {
        //    float newX = Mathf.Clamp(targetScale.x + widthStep, minWidth, maxWidth);
            //   targetScale = new Vector3(newX, targetScale.y, targetScale.z);
            targetScale = rightdir();
        }
  
        if (Input.GetKey(KeyCode.LeftArrow))
        {
           /* float xminus_scale = Mathf.Clamp(targetScale.x - widthStep, mindecheight, maxdecheight);
            targetScale = new Vector3(xminus_scale, targetScale.y, targetScale.z);*/
         targetScale = leftdir();
        }
       
        ////////////////////////////////////////////////////////////////////////////////////

        // Reset when keys are released
        if (Input.GetKeyUp(KeyCode.UpArrow) || Input.GetKeyUp(KeyCode.RightArrow) || Input.GetKeyUp(KeyCode.LeftArrow))
        {
            targetScale = originalScale;
        }
     else if (Input.GetKeyUp(KeyCode.DownArrow))
        {
            targetScale = originalScale;
        }
        // Smoothly move scale toward target
        // changes the player position 
       
    }
   
  
    private void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.tag == "Obstacle")
        {
            Debug.Log("collison occur  furthermore coroutine started according to the length of hit audio sound");
          
            StartCoroutine(stopgameforsec(/*//gamepause)*/));
        }
    }



   
    IEnumerator stopgameforsec(/*(float seconds)*/)
    {
        hitsoundsource.PlayOneShot(hitsoundclip);
      //  yield return new WaitForSeconds(hitsoundclip.length);
        yield return new WaitForSeconds( 3f);
        Time.timeScale = 0f;

        // Show the Play Again panel
        finishpanel.SetActive(true);

       
        /* Time.timeScale = 0f;
         yield return new WaitForSeconds(seconds);
         Time.timeScale = 1f;*/

    }
}












