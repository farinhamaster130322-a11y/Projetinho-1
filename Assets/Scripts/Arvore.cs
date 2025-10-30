using UnityEngine;

public class Arvore : MonoBehaviour

{

    public GameObject efeitoDestruicao;

    public GameObject objetoDropado;

    public string tagDoJogador = "Player";

    public InteracaoKarma InteracaoKarma;

    private bool jogadorPerto = false;

    private void Update()

    {

        if (jogadorPerto)

        {

            if (efeitoDestruicao != null)

            {

                Instantiate(efeitoDestruicao, transform.position, Quaternion.identity);

            }

            if (objetoDropado != null)

            {

                Instantiate(objetoDropado, transform.position, Quaternion.identity);

            }

            GameManager.Instance.tree--;

            Destroy(gameObject);

        }

    }

    private void OnTriggerEnter2D(Collider2D collision)

    {

        if (collision.CompareTag(tagDoJogador))

        {

            jogadorPerto = true;

        }

    }

    private void OnTriggerExit2D(Collider2D collision)

    {

        if (collision.CompareTag(tagDoJogador))

        {

            jogadorPerto = false;

        }

    }

}
 
 