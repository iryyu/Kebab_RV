using System.Collections;
using UnityEngine;

public class PlayerBola : MonoBehaviour
{
    public Transform cam;
    public Transform mao;              // onde a bola fica agarrada
    public float alcance = 3f;
    public float forcaMin = 5f;
    public float forcaMax = 18f;
    public float tempoCarga = 1.2f;    // segundos até à força máxima

    Bola bolaApontada;
    Bola bola;                         // bola que está na mão
    Rigidbody rb;
    Collider col;
    CharacterController cc;
    float carga;
    bool carregando;

    void Start() { cc = GetComponent<CharacterController>(); }

    void Update()
    {
        if (bola == null)
        {
            bolaApontada = null;
            if (Physics.Raycast(cam.position, cam.forward, out RaycastHit hit, alcance))
                bolaApontada = hit.collider.GetComponentInParent<Bola>();

            if (bolaApontada != null && Input.GetKeyDown(KeyCode.E))
                Pegar(bolaApontada);
            return;
        }

        // Com a bola na mão
        if (Input.GetMouseButtonDown(0)) { carregando = true; carga = 0f; }
        if (carregando && Input.GetMouseButton(0))
            carga = Mathf.Min(carga + Time.deltaTime / tempoCarga, 1f);
        if (carregando && Input.GetMouseButtonUp(0))
        {
            Lancar(Mathf.Lerp(forcaMin, forcaMax, carga));
            carregando = false;
        }

        if (Input.GetKeyDown(KeyCode.G)) { carregando = false; Largar(); }
    }

    void Pegar(Bola b)
    {
        bola = b;
        rb = b.GetComponent<Rigidbody>();
        col = b.GetComponentInChildren<Collider>();

        rb.velocity = Vector3.zero;
        rb.angularVelocity = Vector3.zero;
        rb.isKinematic = true;
        col.enabled = false;

        b.transform.SetParent(mao, true);
        b.transform.localPosition = Vector3.zero;
        b.transform.localRotation = Quaternion.identity;
    }

    void Soltar()
    {
        bola.transform.SetParent(null, true);
        col.enabled = true;
        rb.isKinematic = false;
        StartCoroutine(IgnorarJogador(col));
    }

    void Lancar(float forca)
    {
        Rigidbody r = rb;
        Soltar();
        r.velocity = cam.forward * forca;
        r.angularVelocity = cam.right * -8f;   // rotação para trás, como um lançamento
        bola = null; rb = null; col = null;
    }

    void Largar()
    {
        Rigidbody r = rb;
        Soltar();
        r.velocity = cam.forward * 1.5f;
        bola = null; rb = null; col = null;
    }

    // Evita que a bola bata no próprio jogador logo ao sair da mão
    IEnumerator IgnorarJogador(Collider c)
    {
        if (cc != null) Physics.IgnoreCollision(c, cc, true);
        yield return new WaitForSeconds(0.4f);
        if (cc != null && c != null) Physics.IgnoreCollision(c, cc, false);
    }

    void OnGUI()
    {
        GUI.skin.label.fontSize = 22;

        if (bola == null && bolaApontada != null)
            GUI.Label(new Rect(Screen.width / 2 - 70, Screen.height / 2 + 55, 300, 30), "[E] Pegar bola");

        if (bola != null)
        {
            GUI.Label(new Rect(Screen.width / 2 - 200, Screen.height - 100, 500, 30),
                      "Clique esquerdo: lançar (segura para mais força)   G: largar");

            if (carregando)
            {
                float w = 300f;
                GUI.Box(new Rect(Screen.width / 2 - w / 2, Screen.height - 60, w, 20), "");
                GUI.DrawTexture(new Rect(Screen.width / 2 - w / 2, Screen.height - 60, w * carga, 20),
                                Texture2D.whiteTexture);
            }
        }
    }
}