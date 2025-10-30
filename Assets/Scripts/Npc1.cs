using UnityEngine;

using TMPro;

using UnityEngine.UIElements;

using UnityEngine.SceneManagement;

using System;

public class FraseNpc1 : MonoBehaviour

{

    public string tagDonpc = "Npc1";

    public string tagDoJogador = "Player";

    [SerializeField]

    GameObject caixaDeTexto;

    [SerializeField]

    GameObject caixaDeMissao;

    [SerializeField]

    GameObject finalizarMissao;

    [SerializeField]

    GameObject tempoMissao;

    public TextMeshProUGUI timerMissao;

    float tempo = 120.0f;

    public TextMeshProUGUI MensagemTexto;

    [SerializeField]

    public TextMeshProUGUI missionHUD;

    [SerializeField]

    public TextMeshProUGUI treeHUD;

    [SerializeField]

    public TextMeshProUGUI garbageHUD;


    private bool jogadorPerto = false;

    private void Start()

    {

        missionHUD.text = "Missão: Interagir com a placa.";

        tempo = 120.0f;

    }

    private void Update()

    {

        treeHUD.text = "Árvores: " + GameManager.Instance.tree;

        garbageHUD.text = "Lixo: " + GameManager.Instance.garbage;

        if (GameManager.Instance.missionStart)

        {

            tempo -= Time.deltaTime;

            timerMissao.text = "Tempo: " + Convert.ToInt32(tempo) + "s";

        }

        if (tempo <= 0)

        {

            if (GameManager.Instance.garbage == 0 && GameManager.Instance.missionStart && tempo > 0)
            {
                SceneManager.LoadScene(2); // vitória
            }

            else
            {

                SceneManager.LoadScene(3);

            }

        }

        if (GameManager.Instance.garbage == 0)

        {

            missionHUD.text = "Missão: Volte para a placa.";

        }

        if (jogadorPerto && Input.GetKeyDown(KeyCode.E))

        {

            if (!GameManager.Instance.missionStart)

            {

                caixaDeTexto.SetActive(!caixaDeTexto.activeInHierarchy);

                MensagemTexto.text = "Olá Jogador, te peço que recolha o lixo e não destrua as árvores";

                missionHUD.text = "Missão: Coletar todo lixo.";

                GameManager.Instance.missionStart = true;

                tempoMissao.SetActive(true);

            }

            else

            {

                finalizarMissao.SetActive(!finalizarMissao.activeInHierarchy);

            }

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

            caixaDeTexto.SetActive(false);

            jogadorPerto = false;

        }

    }

}

