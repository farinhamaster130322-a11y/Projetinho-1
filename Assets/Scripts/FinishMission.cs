using UnityEngine;
using UnityEngine.SceneManagement;

public class FinishMission : MonoBehaviour
{
    public void Finalizar()
    {
        if (GameManager.Instance.tree > 0 && GameManager.Instance.garbage == 0)
        {
            SceneManager.LoadScene(2);
        }
        else
        {
            SceneManager.LoadScene(3);
        }
    }
}