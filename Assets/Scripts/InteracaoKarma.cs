using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class InteracaoKarma : MonoBehaviour
{
    public GameObject efeitoColeta;
    public GameObject efeitoDestruicao;
    public TextMeshProUGUI uiText;

    private Collider2D objetoProximo;
    public bool interagiuComNPC1 = false;

    private void Update()
    {
        if (objetoProximo == null) return;

        if (Input.GetKeyDown(KeyCode.E))
        {
            string tag = objetoProximo.tag;


            if (tag == "NPC1")
            {
                interagiuComNPC1 = true;
                
            }
            else if (tag == "Lixo")
            {
                if (interagiuComNPC1)
                {
                    KarmaSystem.Instance.ChangeKarma(1); //tentativa de instância, "não testada para ver se esta funcionando"
                    if (efeitoColeta != null)
                        Instantiate(efeitoColeta, objetoProximo.transform.position, Quaternion.identity);

                    Destroy(objetoProximo.gameObject);
                    
                    AtualizarTexto("Lixo coletado! Karma +1");
                }
                else
                {
                    AtualizarTexto("Você precisa falar com o NPC1 antes de coletar o lixo.");
                }
            }
            else if (tag == "Arvore")
            {
                if (interagiuComNPC1)
                {
                    KarmaSystem.Instance.ChangeKarma(-1);
                    if (efeitoDestruicao != null)
                        Instantiate(efeitoDestruicao, objetoProximo.transform.position, Quaternion.identity);

                    Destroy(objetoProximo.gameObject);
                    GameManager.Instance.tree--;
                    AtualizarTexto("Árvore destruída! Karma -1");
                }
                else
                {
                    AtualizarTexto("Você precisa falar com o NPC1 antes de destruir a árvore.");
                }
            }
        }
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Lixo") || other.CompareTag("Arvore") || other.CompareTag("NPC1"))
        {
            objetoProximo = other;
        }
    }
    //aqui ele limpa o texto qnd vc sai de perto
    private void OnTriggerExit2D(Collider2D other)
    {
        if (other == objetoProximo)
        {
            objetoProximo = null;
            AtualizarTexto("");
        }
    }

    private void AtualizarTexto(string mensagem)
    {
        //aqui ele vai atualizar a tela
        if (uiText != null)
        {
            uiText.text = mensagem;
        }
    }
}