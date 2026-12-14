using UnityEngine;
using UnityEngine.SceneManagement;

public class DerrotaPorTiempo : MonoBehaviour
{
    public float tiempo = 60f;
    public GameObject botonReiniciar;
    bool perdio = false;

    void Update()
    {
        if (perdio) return;

        tiempo -= Time.deltaTime;

        if (tiempo <= 0f)
        {
            perdio = true;
            Time.timeScale = 0f;

            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;

            if (botonReiniciar != null)
            {
                botonReiniciar.SetActive(true);
            }

            Debug.Log("Perdiste");
        }
    }

    public void ReiniciarNivel()
    {
        Time.timeScale = 1f;
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }
}