using UnityEngine;
using UnityEngine.SceneManagement;

public class BackMenu : MonoBehaviour
{
    float timer;

    private void Start()
    {
        timer = 5.0f;
    }

    private void Update()
    {
        timer -= Time.deltaTime;

        if(timer <= 0)
        {
            timer = 5;
            SceneManager.LoadScene(0);
        }
    }
}
