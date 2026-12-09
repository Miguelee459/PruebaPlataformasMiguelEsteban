using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerController : MonoBehaviour
{
    [SerializeField] private float velocidad = 5f;
    [SerializeField] private float alturaSalto = 1.5f;
    [SerializeField] public float gravedad = 20f;

    private float velocidadVertical;

    private Rigidbody2D rb;
    private PlayerInput input;
    private SpriteRenderer render;
    private InputAction mover;
    private InputAction saltar;

    private float direccion;
    private bool isGrounded;
    private bool hasKey = false;
    private Vector3 posInicial;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        input=GetComponent<PlayerInput>();
        render = GetComponent<SpriteRenderer>();
        posInicial = transform.position;
        mover = input.actions["Move"];
        saltar = input.actions["Jump"];
    }

    // Update is called once per frame
    void Update()
    {

        MoverPersonaje();

        if (direccion<0)
        {
            render.flipX = true;
        }
        if (direccion>0)
        {
            render.flipX = false;
        }
        
        if (transform.position.y<-10)
        {
            transform.position = posInicial;
        }

        SaltarPersonaje();



    }

    void MoverPersonaje()
    {
        Vector2 entrada = mover.ReadValue<Vector2>();

        rb.AddForce(mover.ReadValue<Vector2>()*velocidad, ForceMode2D.Force);

        direccion = entrada.x;
    }

    void SaltarPersonaje()
    {
        if (saltar.WasPressedThisFrame())
        {
            rb.AddForce(Vector2.up * alturaSalto,ForceMode2D.Impulse);
            isGrounded = false;
        }
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if(collision.gameObject.tag=="Key")
        {
            Destroy(collision.gameObject);
            hasKey = true;
        }

        if (collision.gameObject.tag=="Door" && hasKey)
        {
            Destroy(gameObject);
        }

        if (collision.gameObject.tag=="Enemy")
        {
            transform.position=posInicial;
        }
        isGrounded = true;

    }
}
