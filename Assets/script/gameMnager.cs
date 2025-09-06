using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

public class gameMnager : MonoBehaviour
{
    public playerHealt vidas;
    public TextMeshProUGUI coinText;
    public TextMeshProUGUI vidasText;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {

    }

    // Update is called once per frame
    void Update()
    {
        //cerrar el juego
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            Application.Quit();
        }
        //reiniciar el juego

        if (Input.GetKeyDown(KeyCode.R)) //|| vidas.lives <= 0)
        {
            reiniciar();
        }


    }
    public void reiniciar()
    {
        SceneManager.LoadScene("SampleScene");
    }

}
