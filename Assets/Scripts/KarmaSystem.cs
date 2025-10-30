using UnityEngine;

public class KarmaSystem : MonoBehaviour
{
    public static KarmaSystem Instance;

    [Range(-100, 100)]
    public int currentKarma = 0;

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject); 
        }
        else
        {
            Destroy(gameObject);
        }
    }

    public void ChangeKarma(int amount)
    {
        currentKarma += amount;
        currentKarma = Mathf.Clamp(currentKarma, -100, 100);
        Debug.Log("Karma Atual: " + currentKarma);
    }

    public string GetKarmaStatus()
    {
        if (currentKarma >= 50)
            return "Bom";
        else if (currentKarma <= -50)
            return "Ruim";
        else
            return "Neutro";
    }
}