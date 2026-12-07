using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance;

    public List<IngredientData> allIngredients;
    public Customer clientePrefab;
    public Transform[] slots;
    public Transform entrada;          // de onde os clientes saem
    public Transform[] caminhoPorta;   // pontos por onde passam, da entrada até dentro da loja
    public Transform pontoKebab;
    public GameObject kebabFeitoPrefab;
    public float tempoEntreClientes = 8f;

    public float escalaNoPrato = 1f;
    [Range(0.2f, 1f)] public float empilhar = 0.7f;

    Customer[] clientes;
    List<IngredientData> current = new List<IngredientData>();
    List<GameObject> camadas = new List<GameObject>();
    GameObject kebabFeito;
    bool fechado;
    float alturaAtual;
    int money;
    string mensagem = "";
    float msgTimer;
    float spawnTimer = 0.5f;

    void Awake() { Instance = this; }

    void Start()
    {
        clientes = new Customer[slots.Length];
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Q)) ClearKebab();
        if (msgTimer > 0) msgTimer -= Time.deltaTime;

        spawnTimer -= Time.deltaTime;
        if (spawnTimer <= 0)
        {
            TrySpawn();
            spawnTimer = tempoEntreClientes;
        }
    }

    void TrySpawn()
    {
        for (int i = 0; i < clientes.Length; i++)
        {
            if (clientes[i] == null)
            {
                Vector3 inicio = new Vector3(entrada.position.x, slots[i].position.y, entrada.position.z);
                Customer c = Instantiate(clientePrefab, inicio, Quaternion.identity);
                c.NovoPedido(allIngredients);
                c.IrPara(RotaEntrada(slots[i].position));
                clientes[i] = c;
                return;
            }
        }
    }

    List<Vector3> RotaEntrada(Vector3 lugar)
    {
        List<Vector3> l = new List<Vector3>();
        foreach (var p in caminhoPorta) l.Add(p.position);
        l.Add(lugar);
        return l;
    }

    List<Vector3> RotaSaida()
    {
        List<Vector3> l = new List<Vector3>();
        for (int i = caminhoPorta.Length - 1; i >= 0; i--) l.Add(caminhoPorta[i].position);
        l.Add(entrada.position);
        return l;
    }

    public void AddIngredient(IngredientData d, GameObject modelo)
    {
        if (fechado) { Mostrar("Entrega primeiro o kebab fechado!"); return; }

        // O primeiro ingrediente tem de ser o pão
        if (current.Count == 0 && d.name != "Pao")
        {
            Mostrar("Começa pelo pão!");
            return;
        }

        current.Add(d);

        GameObject copia = Instantiate(modelo, modelo.transform.position, modelo.transform.rotation);
        copia.name = d.nome + " (camada)";
        copia.transform.localScale = modelo.transform.lossyScale * escalaNoPrato;

        foreach (var s in copia.GetComponentsInChildren<IngredientSource>()) Destroy(s);
        foreach (var col in copia.GetComponentsInChildren<Collider>()) Destroy(col);

        Renderer[] rs = copia.GetComponentsInChildren<Renderer>();
        if (rs.Length > 0)
        {
            Bounds b = rs[0].bounds;
            foreach (var r in rs) b.Encapsulate(r.bounds);

            Vector3 alvo = new Vector3(pontoKebab.position.x,
                                       pontoKebab.position.y + alturaAtual,
                                       pontoKebab.position.z);
            Vector3 desloc = new Vector3(alvo.x - b.center.x, alvo.y - b.min.y, alvo.z - b.center.z);
            copia.transform.position += desloc;

            alturaAtual += b.size.y * empilhar;
        }
        else
        {
            copia.transform.position = pontoKebab.position + Vector3.up * alturaAtual;
            alturaAtual += 0.1f;
        }

        copia.transform.SetParent(pontoKebab, true);
        camadas.Add(copia);
    }

    public void FecharKebab()
    {
        if (fechado) { Mostrar("O kebab já está fechado!"); return; }
        if (current.Count == 0) { Mostrar("Ainda não tens ingredientes!"); return; }

        foreach (var c in camadas) Destroy(c);
        camadas.Clear();
        alturaAtual = 0f;

        kebabFeito = Instantiate(kebabFeitoPrefab, new Vector3(-1.25f, 0.70f, -3.83f), pontoKebab.rotation);
        fechado = true;
        Mostrar("Kebab fechado! Entrega ao cliente.");
    }

    public void ClearKebab()
    {
        current.Clear();
        foreach (var c in camadas) Destroy(c);
        camadas.Clear();
        alturaAtual = 0f;
        if (kebabFeito != null) Destroy(kebabFeito);
        fechado = false;
    }

    public void Deliver(Customer c)
    {
        if (!c.Chegou || c.Saindo) { Mostrar("O cliente ainda não chegou!"); return; }
        if (!fechado) { Mostrar("Fecha o kebab primeiro (E no prato)!"); return; }

        bool certo = c.GetPedido().Select(i => i.nome).OrderBy(n => n)
                     .SequenceEqual(current.Select(i => i.nome).OrderBy(n => n));

        if (certo) { money += 10; Mostrar("Perfeito! +10 €"); }
        else Mostrar("Pedido errado!");

        ClearKebab();

        for (int i = 0; i < clientes.Length; i++)
            if (clientes[i] == c) clientes[i] = null;

        c.Sair(RotaSaida());
        spawnTimer = Mathf.Min(spawnTimer, 2f);
    }

    void Mostrar(string m) { mensagem = m; msgTimer = 2f; }

    void OnGUI()
    {
        GUI.skin.label.fontSize = 22;

        string txt = "Dinheiro: " + money + " €\n\nKebab (Q limpa):\n";
        foreach (var i in current) txt += "- " + i.nome + "\n";
        GUI.Label(new Rect(20, 20, 400, 500), txt);

        if (msgTimer > 0)
            GUI.Label(new Rect(Screen.width / 2 - 100, 80, 500, 40), mensagem);
    }
}