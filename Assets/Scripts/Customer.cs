using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class Customer : MonoBehaviour
{
    public TMP_Text balao;
    public float chanceCarne = 0.8f;
    public float velocidade = 2f;
    public float saltito = 0.06f; // altura do balanço ao andar

    List<IngredientData> pedido = new List<IngredientData>();
    List<Vector3> rota = new List<Vector3>();
    int idx;
    float baseY;
    bool andando;
    bool saindo;
    bool chegou;

    public bool Chegou { get { return chegou; } }
    public bool Saindo { get { return saindo; } }

    void Awake() { baseY = transform.position.y; }

    public void NovoPedido(List<IngredientData> todos)
    {
        pedido.Clear();
        List<IngredientData> restantes = new List<IngredientData>(todos);

        IngredientData pao = restantes.Find(i => i.name == "Pao");
        if (pao != null) { pedido.Add(pao); restantes.Remove(pao); }

        IngredientData carne = restantes.Find(i => i.name == "Carne");
        if (carne != null)
        {
            if (Random.value < chanceCarne) pedido.Add(carne);
            restantes.Remove(carne);
        }

        int extras = Mathf.Min(Random.Range(1, 3), restantes.Count);
        for (int i = 0; i < extras; i++)
        {
            int n = Random.Range(0, restantes.Count);
            pedido.Add(restantes[n]);
            restantes.RemoveAt(n);
        }

        string txt = "Quero:\n";
        foreach (var p in pedido) txt += p.nome + "\n";
        balao.text = txt;
    }

    public List<IngredientData> GetPedido() { return pedido; }

    // Anda por uma lista de pontos até ao lugar no balcão
    public void IrPara(List<Vector3> pontos)
    {
        rota = new List<Vector3>(pontos);
        idx = 0;
        andando = true;
        chegou = false;
        balao.gameObject.SetActive(false);
    }

    // Volta pelos pontos e desaparece no fim
    public void Sair(List<Vector3> pontos)
    {
        rota = new List<Vector3>(pontos);
        idx = 0;
        andando = true;
        saindo = true;
        chegou = false;
        balao.gameObject.SetActive(false);
    }

    void Update()
    {
        if (andando && idx < rota.Count)
        {
            Vector3 atual = new Vector3(transform.position.x, 0, transform.position.z);
            Vector3 alvo = new Vector3(rota[idx].x, 0, rota[idx].z);
            Vector3 dir = alvo - atual;

            if (dir.magnitude < 0.08f)
            {
                idx++;
                if (idx >= rota.Count)
                {
                    andando = false;
                    transform.position = new Vector3(alvo.x, baseY, alvo.z);
                    if (saindo) { Destroy(gameObject); return; }
                    chegou = true;
                    transform.rotation = Quaternion.Euler(0, 180, 0);
                    balao.gameObject.SetActive(true);
                }
            }
            else
            {
                Vector3 novo = Vector3.MoveTowards(atual, alvo, velocidade * Time.deltaTime);
                float bob = Mathf.Abs(Mathf.Sin(Time.time * velocidade * 3f)) * saltito;
                transform.position = new Vector3(novo.x, baseY + bob, novo.z);
                transform.rotation = Quaternion.Slerp(transform.rotation,
                                     Quaternion.LookRotation(dir), 6f * Time.deltaTime);
            }
        }

        if (Camera.main != null)
            balao.transform.rotation = Camera.main.transform.rotation;
    }
}