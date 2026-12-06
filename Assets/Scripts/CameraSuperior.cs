using UnityEngine;

public class CameraSuperior : MonoBehaviour
{
    [SerializeField] private Transform jugador;
    [SerializeField] private float suavitat = 5f;

    private Vector3 separacio;

    private void Start()
    {
        separacio = transform.position - jugador.position;
    }

    private void LateUpdate()
    {
        Vector3 desti = transform.position;
        desti.x = jugador.position.x + separacio.x;
        desti.z = jugador.position.z + separacio.z;

        float distancia = Vector3.Distance(desti, transform.position);
        transform.position = distancia > 8f
            ? desti
            : Vector3.Lerp(transform.position, desti, suavitat * Time.deltaTime);
    }
}

