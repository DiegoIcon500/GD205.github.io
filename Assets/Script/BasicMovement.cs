using UnityEngine;

public class BasicMovement : MonoBehaviour
{
    public Transform hazard;
    Vector3 startPos;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        startPos = transform.position;
    }

    // Update is called once per frame
    void Update()
    {
        //if (Input.GetKeyDown(KeyCode.Space)) 
        // adding W movement
        if (Input.GetKeyDown("w"))
        {
            Debug.Log("W Key pressed");
            transform.position += new Vector3(0f, 0f, 1f);
        }

        // movement backwards
        if (Input.GetKeyDown("s"))
        {
            Debug.Log("S key pressed");
            transform.position += new Vector3(0f, 0f, -1f);

        }
        // movement left
        if (Input.GetKeyDown("a"))
        {
            Debug.Log("A key pressed");
            transform.position += new Vector3(-1f, 0f, 0f);
        }

        // movement right
        if (Input.GetKeyDown("d"))
        {
            Debug.Log("d was pressed");
            transform.position += new Vector3(1f, 0f, 0f);
        }

        // up movement 
        if (Input.GetKeyDown("e"))
        {
            Debug.Log("E was pressed");
            transform.position += new Vector3(0f, 1f, 0f);
        }

        if (Input.GetKeyDown("q"))
        {
            Debug.Log("Q was pressed");
            transform.position += new Vector3(0f, -1f, 0f);
        }

        //Negative effect
        // if (currentPosition != Vector3(2f, 1f, 5f) {
        // {
        //  transform.position += new Vector3(0f, 0f, -1f);
        // }

        //grabing position with transform.position
        // == means checking if its the exact value
        // checking position from new vector3
        // changing position to 0,0,0
        if (transform.position == hazard.position)
       {
           transform.position = startPos;
       }
    }
}
