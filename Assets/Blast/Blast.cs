using UnityEngine;

public class Blast : MonoBehaviour
{
    public float speed = 4f;
    Animator animator;
    public GameObject obj;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        animator = GetComponent<Animator>();
    }

    // Update is called once per frame
    void Update()
    {
        if ()
        {
            transform.Translate(speed * Vector2.right * Time.deltaTime);
        }
        fo

        Destroy(gameObject, 3);
    }
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Boundary"))
        {
            Destroy(gameObject);
        }
    }
}
