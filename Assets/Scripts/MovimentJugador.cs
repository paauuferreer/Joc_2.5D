using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(CharacterController))]
public class MovimentJugador : MonoBehaviour
{
    [SerializeField] private float velocitat = 5.5f;
    [SerializeField] private float forcaDesBot = 7.5f;
    [SerializeField] private float gravetat = 21f;
    [SerializeField] private Transform model;
    [SerializeField] private Transform arribada;

    private CharacterController controlador;
    private Vector3 inici;
    private Quaternion girInicial;
    private float velocitatVertical;
    private bool nivellAcabat;

    private void Awake()
    {
        controlador = GetComponent<CharacterController>();
        inici = transform.position;
        girInicial = model.localRotation;
    }

    private void Update()
    {
        Keyboard teclat = Keyboard.current;
        if (teclat == null)
            return;

        if (teclat.rKey.wasPressedThisFrame)
        {
            TornarAComencar();
            return;
        }

        if (nivellAcabat)
            return;

        Vector3 direccio = Vector3.zero;
        if (teclat.aKey.isPressed || teclat.leftArrowKey.isPressed)
            direccio.x -= 1f;
        if (teclat.dKey.isPressed || teclat.rightArrowKey.isPressed)
            direccio.x += 1f;
        if (teclat.wKey.isPressed || teclat.upArrowKey.isPressed)
            direccio.z += 1f;
        if (teclat.sKey.isPressed || teclat.downArrowKey.isPressed)
            direccio.z -= 1f;

        direccio.Normalize();
        if (direccio != Vector3.zero)
            model.localRotation = Quaternion.LookRotation(-direccio);

        if (controlador.isGrounded)
        {
            velocitatVertical = -2f;
            if (teclat.spaceKey.wasPressedThisFrame)
                velocitatVertical = forcaDesBot;
        }

        velocitatVertical -= gravetat * Time.deltaTime;
        Vector3 moviment = direccio * velocitat;
        moviment.y = velocitatVertical;
        controlador.Move(moviment * Time.deltaTime);

        if (transform.position.y < -5f)
        {
            TornarAComencar();
            return;
        }

        Vector3 distanciaArribada = transform.position - arribada.position;
        if (controlador.isGrounded && Mathf.Abs(distanciaArribada.x) < 0.9f
            && Mathf.Abs(distanciaArribada.z) < 1.2f && Mathf.Abs(distanciaArribada.y) < 0.25f)
            nivellAcabat = true;
    }

    private void TornarAComencar()
    {
        controlador.enabled = false;
        transform.position = inici;
        controlador.enabled = true;
        model.localRotation = girInicial;
        velocitatVertical = 0f;
        nivellAcabat = false;
    }

    private void OnGUI()
    {
        float escala = Mathf.Min(Screen.width / 960f, Screen.height / 540f);
        GUI.matrix = Matrix4x4.Scale(new Vector3(escala, escala, 1f));

        GUI.Box(new Rect(20, 20, 352, 83), "");
        GUI.Label(new Rect(32, 28, 328, 22), "BOT ENTRE PINS");
        GUI.Label(new Rect(32, 48, 328, 22), "Travessa ses plataformes fins a sa bandera.");
        GUI.Label(new Rect(32, 71, 328, 22), "WASD o fletxes: moure't  ·  Espai: botar  ·  R: tornar");

        if (nivellAcabat)
        {
            float x = Screen.width / escala / 2f - 123f;
            float y = Screen.height / escala / 2f - 45f;
            GUI.Box(new Rect(x, y, 246, 90), "");
            GUI.Label(new Rect(x + 24, y + 18, 200, 22), "Has arribat a sa bandera!");
            GUI.Label(new Rect(x + 24, y + 48, 200, 22), "Pitja R per tornar a jugar.");
        }
    }
}

