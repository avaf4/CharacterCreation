using UnityEngine;

public class player : MonoBehaviour
{
    Animator animator;
    public float speed = 4f;

    public GameObject BlastPrefab;

    public float blast_x_offset = 0f;
    public float blast_y_offset = 0f;   
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        // set the reference to the animator
        animator = GetComponent<Animator>();
    }

    // Update is called once per frame
    void Update()
    {
        // when user presses S, the character walks forward
        if (Input.GetKeyDown(KeyCode.S) || Input.GetAxis("Vertical") < -0.5f)
        {
            transform.Translate(speed * Vector2.down * Time.deltaTime);
            animator.SetBool("front_walking", true);
        }
        else
        {
            animator.SetBool("front_walking", false);
        }
        // when user presses W, the character walks backwards
        if (Input.GetKeyDown(KeyCode.W) || Input.GetAxis("Vertical") > 0.5f)
        {
            transform.Translate(speed * Vector2.up * Time.deltaTime);
            animator.SetBool("back_walking", true);
        }
        else
        {
            animator.SetBool("back_walking", false);
        }
        // when user presses A, the character walks left
        if (Input.GetKeyDown(KeyCode.A) || Input.GetAxis("Horizontal") < -0.5f)
        {
            transform.Translate(speed * Vector2.left * Time.deltaTime);
            animator.SetBool("left_walking", true);
        }
        else
        {
            animator.SetBool("left_walking", false);
        }
        // when user presses D, the character walks right
        if (Input.GetKeyDown(KeyCode.D) || Input.GetAxis("Horizontal") > 0.5f)
        {
            transform.Translate(speed * Vector2.right * Time.deltaTime);
            animator.SetBool("right_walking", true);
        }
        else
        {
            animator.SetBool("right_walking", false);
        }

        fire();
    }
    private void fire()
    {
        if (Input.GetButtonDown("Fire1"))
        {
            GameObject obj;
            obj = Instantiate(BlastPrefab);
            
            obj.transform.position = transform.position + Vector3.right * blast_x_offset + Vector3.down * blast_y_offset;
            // move the blast to the player's position
            if (animator.GetCurrentAnimatorStateInfo(0).IsName("front_walking") || animator.GetCurrentAnimatorStateInfo(0).IsName("front_standing"))
            {
                obj.transform.rotation = Quaternion.Euler(0, 0, 270);
            }
            else if (animator.GetCurrentAnimatorStateInfo(0).IsName("back_walking") || animator.GetCurrentAnimatorStateInfo(0).IsName("back_standing"))
            {
                obj.transform.rotation = Quaternion.Euler(0, 0, 90);
            }
            else if (animator.GetCurrentAnimatorStateInfo(0).IsName("left_walking") || animator.GetCurrentAnimatorStateInfo(0).IsName("left_standing"))
            {
                obj.transform.rotation = Quaternion.Euler(0, 0, 180);
            }
            
        }
    }
}
