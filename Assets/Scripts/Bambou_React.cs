using UnityEngine;

public class Bambou_React : MonoBehaviour
{
    [SerializeField] private Animator animator; 
    private float horizontalMove = 0f; 
    private float runSpeed = 40f; 
    private bool isGrounded; 

    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        horizontalMove = Input.GetAxisRaw("Horizontal") * runSpeed; 
        animator.SetFloat("Speed", Mathf.Abs(horizontalMove)); 


    }
}
