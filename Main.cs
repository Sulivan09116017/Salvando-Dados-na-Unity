using UnityEngine;

public class Main : MonoBehaviour
{
    Json json;
    void Start()
    {
        json = new Json();
        json.Save();

        PlayerPrefs.SetFloat("Vida", 10);
        PlayerPrefs.SetInt("Pontuacao", 1);
        PlayerPrefs.SetString("Nome", "Jogador1");

        PlayerPrefs.GetFloat("Vida");
        PlayerPrefs.GetInt("Pontuacao");
        PlayerPrefs.GetString("Nome");

    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
