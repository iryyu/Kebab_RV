using UnityEngine;

public class PlayerInteract : MonoBehaviour
{
    public Transform cam;
    public float range = 6f;

    IngredientSource ingrediente;
    Customer cliente;
    PratoInteract prato;

    void Update()
    {
        ingrediente = null;
        cliente = null;
        prato = null;

        if (Physics.Raycast(cam.position, cam.forward, out RaycastHit hit, range))
        {
            ingrediente = hit.collider.GetComponent<IngredientSource>();
            cliente = hit.collider.GetComponent<Customer>();
            prato = hit.collider.GetComponent<PratoInteract>();
        }

        if (Input.GetKeyDown(KeyCode.E))
        {
            if (ingrediente != null) ingrediente.Interact();
            else if (prato != null) prato.Interact();
            else if (cliente != null) GameManager.Instance.Deliver(cliente);
        }
    }

    void OnGUI()
    {
        GUI.Label(new Rect(Screen.width / 2 - 4, Screen.height / 2 - 10, 20, 20), "+");

        string dica = "";
        if (ingrediente != null && ingrediente.data != null) dica = "[E] " + ingrediente.data.nome;
        else if (prato != null) dica = "[E] Fechar kebab";
        else if (cliente != null) dica = "[E] Entregar kebab";

        if (dica != "")
            GUI.Label(new Rect(Screen.width / 2 - 60, Screen.height / 2 + 20, 300, 30), dica);
    }
}