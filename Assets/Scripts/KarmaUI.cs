using TMPro;

using UnityEngine;

public class KarmaUI : MonoBehaviour

{

    public TextMeshProUGUI karmaText;

    void Update()

    {

        if (KarmaSystem.Instance != null)

        {

            int karma = KarmaSystem.Instance.currentKarma;

            //karmaText.text = "Karma: " + karma.ToString();

        }

    }

}
