using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MoveToClickPosition : MonoBehaviour
{
    //UnityEngine.AI.NavMeshAgent agent;

    public float speed = 0.1f;
    private Vector2 targetPosition;
    private bool isMoving = false;
    private Rigidbody2D rb;

        
        
    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        rb.freezeRotation = true;
        targetPosition = rb.position;
    }
        
        void Update() 
        {
             // Detect Left Click
            if (Input.GetMouseButton(0)) 
            {
                // Convert mouse click position to world coordinates
                Vector3 mousePos = Camera.main.ScreenToWorldPoint(Input.mousePosition);
                targetPosition = new Vector2(mousePos.x, mousePos.y);
                isMoving = true;
            }
        }

    void FixedUpdate()
    {
        if (isMoving)
        {
            // Move the Rigidbody toward the target position
            Vector2 newPos = Vector2.MoveTowards(rb.position, targetPosition, speed * Time.fixedDeltaTime);
            rb.MovePosition(newPos);

            // Stop moving once we are close enough to the target
            if (Vector2.Distance(rb.position, targetPosition) < 0.05f)
            {
                isMoving = false;
            }
        }
    }
}
