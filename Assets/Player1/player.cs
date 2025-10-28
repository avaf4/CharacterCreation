using UnityEngine;

public class player : MonoBehaviour
{
    Animator animator;
    public float speed = 4f;
    float x, y;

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
        x = Input.GetAxis("Horizontal");
        y = Input.GetAxis("Vertical");

        if (Input.GetButtonDown("Fire1"))
        {
            GameObject obj;
            obj = Instantiate(BlastPrefab);
            // move the fireball to the dragon's position
            obj.transform.position = transform.position + Vector3.right * blast_x_offset + Vector3.up * blast_y_offset;
        }
    // when user presses S, the character walks forward
        if (y < -0.5)
        {
            transform.Translate(speed * Vector2.down * Time.deltaTime);
            animator.SetBool("front_walking", true);
        }
        else
        {
            animator.SetBool("front_walking", false);
        }
    // when user presses W, the character walks backwards
        if (y > 0.5)
        {
            transform.Translate(speed * Vector2.up * Time.deltaTime);
            animator.SetBool("back_walking", true);
        }
        else
        {
            animator.SetBool("back_walking", false);
        }
    // when user presses A, the character walks left
        if (x < -0.5)
        {
            transform.Translate(speed * Vector2.left * Time.deltaTime);
            animator.SetBool("left_walking", true);
        }
        else
        {
            animator.SetBool("left_walking", false);
        }
    // when user presses D, the character walks right
        if (x > 0.5)
        {
            transform.Translate(speed * Vector2.right * Time.deltaTime);
            animator.SetBool("right_walking", true);
        }
        else
        {
            animator.SetBool("right_walking", false);
        }
    }
}
