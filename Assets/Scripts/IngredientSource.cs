using UnityEngine;

public class IngredientSource : MonoBehaviour
{
    public IngredientData data;
    public GameObject modeloNoPrato; // opcional: modelo que aparece no prato

    public void Interact()
    {
        GameObject modelo = modeloNoPrato != null ? modeloNoPrato : gameObject;
        GameManager.Instance.AddIngredient(data, modelo);
    }
}