using UnityEngine;

public class PlayerEmpurra : MonoBehaviour
{
    public float forca = 1.2f;        // quanto a bola é empurrada em relação à tua velocidade
    public float velocidadeMinima = 2f; // empurrão mínimo, mesmo a andar devagar

    CharacterController cc;

    void Start() { cc = GetComponent<CharacterController>(); }

    // O Unity chama isto sempre que o CharacterController bate em algo
    void OnControllerColliderHit(ControllerColliderHit hit)
    {
        Rigidbody corpo = hit.collider.attachedRigidbody;
        if (corpo == null || corpo.isKinematic) return;

        // Não empurrar se estiveres em cima do objeto
        if (hit.moveDirection.y < -0.3f) return;

        Vector3 dir = new Vector3(hit.moveDirection.x, 0f, hit.moveDirection.z).normalized;
        float vel = Mathf.Max(velocidadeMinima, cc.velocity.magnitude * forca);

        corpo.velocity = new Vector3(dir.x * vel, corpo.velocity.y, dir.z * vel);
    }
}