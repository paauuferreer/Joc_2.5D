using UnityEngine;

public class CamaraSuperior : MonoBehaviour
{
    [SerializeField] private Transform jugador;
    [SerializeField] private float suavidad = 5f;

    private Vector3 desplazamiento;

    private void Start()
    {
        desplazamiento = transform.position - jugador.position;
    }

    private void LateUpdate()
    {
        Vector3 destino = transform.position;
        destino.x = jugador.position.x + desplazamiento.x;
        destino.z = jugador.position.z + desplazamiento.z;

        // Evita recorrer todo el nivel con la cámara tras un reinicio lejano.
        float distancia = Vector3.Distance(destino, transform.position);
        transform.position = distancia > 8f
            ? destino
            : Vector3.Lerp(transform.position, destino, suavidad * Time.deltaTime);
    }
}

