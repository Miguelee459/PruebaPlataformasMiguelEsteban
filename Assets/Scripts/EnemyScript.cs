using UnityEngine;

public class EnemyScript : MonoBehaviour
{
    private float direccion = 1f;
    private SpriteRenderer render;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        render = GetComponent<SpriteRenderer>();
    }

    // Update is called once per frame
    void Update()
    {
        if (direccion < 0)
        {
            render.flipX = false;
        }
        if (direccion > 0)
        {
            render.flipX = true;
        }

        transform.position = new Vector3(transform.position.x + 3f * direccion * Time.deltaTime,transform.position.y,transform.position.z);

        if (transform.position.x >2f)
        {
            direccion = -1f;
        }
        if (transform.position.x < -2f)
        {
            direccion = 1f;
        }
    }
}
