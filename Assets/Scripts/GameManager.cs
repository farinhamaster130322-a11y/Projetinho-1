using System.Collections;
using TMPro;
using UnityEngine;


public class GameManager : MonoBehaviour

{
    public TextMeshProUGUI MensagemTexto;

    public bool missionStart;

    public int tree = 6;

    public int garbage = 4;

    public static GameManager Instance { get; private set; }

    void Start()

    {

        Instance = this;

        missionStart = false;

    }
    public void MostrarMensagem(string mensagem)
    {
        MensagemTexto.text = mensagem;
        StartCoroutine(LimparMensagem());
    }
    private IEnumerator LimparMensagem()
    {
        yield return new WaitForSeconds(2f);
        MensagemTexto.text = "";
    }

}
