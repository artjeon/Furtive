using UnityEngine;

public class DirecaoAnimator : MonoBehaviour
{
    public Animator animator;
    public SpriteRenderer spriteRenderer;

    private Vector3 lastPosition;
    private Vector3 velocity;

    private void Start()
    {
        if (animator == null) animator = GetComponent<Animator>();
        if (spriteRenderer == null) spriteRenderer = GetComponent<SpriteRenderer>();
        lastPosition = transform.position;
    }

    private void Update()
    {
        velocity = (transform.position - lastPosition) / Time.deltaTime;
        lastPosition = transform.position;

        float absX = Mathf.Abs(velocity.x);
        float absZ = Mathf.Abs(velocity.z);

        if (absZ >= absX)
        {
            if (velocity.z > 0) animator.SetInteger("direcao", 3); 
            else if (velocity.z < 0) animator.SetInteger("direcao", 1); 
        }
        else
        {
            animator.SetInteger("direcao", 2); 

            if (velocity.x > 0)
                spriteRenderer.flipX = true; 
            else if (velocity.x < 0)
                spriteRenderer.flipX = false; 
        }
    }
}
