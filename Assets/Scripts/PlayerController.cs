using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using static UnityEditor.Progress;

public class PlayerController : MonoBehaviour
{
    public InputAction MoveAction;
    private GameObject itemProximo;
    [SerializeField]
    float interactionDistance = 1f;
    Animator anim;
    [SerializeField]
    TextMeshPro MensagemTexto;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        MoveAction.Enable();
        anim = GetComponent<Animator>();
    }

    // Update is called once per frame

    void Update()
    {
        GameManager.Instance.garbage = GameObject.FindGameObjectsWithTag("Lixo").Length;
        Vector2 move = MoveAction.ReadValue<Vector2>();
        anim.SetFloat("MoveX", move.x);
        anim.SetFloat("MoveY", move.y);
        Vector2 position = (Vector2)transform.position + move * 0.01f;
        transform.position = position;

        VerificarItensProximos();

        if (GameManager.Instance.missionStart)
        {
            if (Input.GetKeyDown(KeyCode.E))
            {
                if (itemProximo != null)
                {


                    float distance = Vector3.Distance(transform.position, itemProximo.transform.position);

                    if (distance <= interactionDistance)
                    {
                        Destroy(itemProximo);
                        GameManager.Instance.MostrarMensagem("Você coletou um item!");
                    }
                }
            }
        }
    }

    void VerificarItensProximos()
    {
        GameObject[] itens = GameObject.FindGameObjectsWithTag("Lixo");
        itemProximo = null;

        

        float minDistance = Mathf.Infinity;

        foreach (GameObject item in itens)
        {
            float distance = Vector3.Distance(transform.position, item.transform.position);

            if (distance < minDistance)
            {
                minDistance = distance;
                itemProximo = item;
            }
        }

    }

}