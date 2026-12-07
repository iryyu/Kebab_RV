using UnityEngine;

public class Bola : MonoBehaviour
{
    Vector3 posInicial;
    Rigidbody rb;

    void Start()
    {
        posInicial = transform.position;
        rb = GetComponent<Rigidbody>();
    }

    void Update()
    {
        // Se cair para fora do mapa, volta ao sítio inicial
        if (transform.position.y < -20f)
        {
            if (rb != null) { rb.velocity = Vector3.zero; rb.angularVelocity = Vector3.zero; }
            transform.position = posInicial;
        }
    }
}