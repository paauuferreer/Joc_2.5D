using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(CharacterController))]
public class MovimientoJugador : MonoBehaviour
{
    [SerializeField] private float velocidad = 5.5f;
    [SerializeField] private float fuerzaSalto = 7.5f;
    [SerializeField] private float gravedad = 21f;
    [SerializeField] private Transform modelo;
    [SerializeField] private Transform meta;

    private CharacterController controlador;
    private Vector3 inicio;
    private Quaternion giroInicial;
    private float velocidadVertical;
    private bool nivelCompletado;

    private void Awake()
    {
        controlador = GetComponent<CharacterController>();
        inicio = transform.position;
        giroInicial = modelo.localRotation;
    }

    private void Update()
    {
        Keyboard teclado = Keyboard.current;
        if (teclado == null)
            return;

        if (teclado.rKey.wasPressedThisFrame)
        {
            Reiniciar();
            return;
        }

        if (nivelCompletado)
            return;

        Vector3 direccion = Vector3.zero;
        if (teclado.aKey.isPressed || teclado.leftArrowKey.isPressed)
            direccion.x -= 1f;
        if (teclado.dKey.isPressed || teclado.rightArrowKey.isPressed)
            direccion.x += 1f;
        if (teclado.wKey.isPressed || teclado.upArrowKey.isPressed)
            direccion.z += 1f;
        if (teclado.sKey.isPressed || teclado.downArrowKey.isPressed)
            direccion.z -= 1f;

        // Normalizar mantiene la misma velocidad al ir en diagonal.
        direccion.Normalize();
        if (direccion != Vector3.zero)
            modelo.localRotation = Quaternion.LookRotation(-direccion);

        if (controlador.isGrounded)
        {
            // Una pequeña velocidad hacia abajo mantiene el contacto con el suelo.
            velocidadVertical = -2f;
            if (teclado.spaceKey.wasPressedThisFrame)
                velocidadVertical = fuerzaSalto;
        }

        velocidadVertical -= gravedad * Time.deltaTime;
        Vector3 movimiento = direccion * velocidad;
        movimiento.y = velocidadVertical;
        controlador.Move(movimiento * Time.deltaTime);

        if (transform.position.y < -5f)
        {
            Reiniciar();
            return;
        }

        // La meta se alcanza al aterrizar dentro de la zona de la bandera.
        Vector3 distanciaMeta = transform.position - meta.position;
        if (controlador.isGrounded && Mathf.Abs(distanciaMeta.x) < 0.9f
            && Mathf.Abs(distanciaMeta.z) < 1.2f && Mathf.Abs(distanciaMeta.y) < 0.25f)
            nivelCompletado = true;
    }

    private void Reiniciar()
    {
        controlador.enabled = false;
        transform.position = inicio;
        controlador.enabled = true;
        modelo.localRotation = giroInicial;
        velocidadVertical = 0f;
        nivelCompletado = false;
    }

    private void OnGUI()
    {
        float escala = Mathf.Min(Screen.width / 960f, Screen.height / 540f);
        GUI.matrix = Matrix4x4.Scale(new Vector3(escala, escala, 1f));

        GUI.Box(new Rect(20, 20, 352, 83), "");
        GUI.Label(new Rect(32, 28, 328, 22), "SALTO ENTRE PINOS");
        GUI.Label(new Rect(32, 48, 328, 22), "Cruza las plataformas y llega a la bandera.");
        GUI.Label(new Rect(32, 71, 328, 22), "WASD o flechas: mover   ·   Espacio: saltar   ·   R: reiniciar");

        if (nivelCompletado)
        {
            float x = Screen.width / escala / 2f - 123f;
            float y = Screen.height / escala / 2f - 45f;
            GUI.Box(new Rect(x, y, 246, 90), "");
            GUI.Label(new Rect(x + 24, y + 18, 200, 22), "¡Has llegado a la bandera!");
            GUI.Label(new Rect(x + 24, y + 48, 200, 22), "Pulsa R para volver a jugar.");
        }
    }
}

