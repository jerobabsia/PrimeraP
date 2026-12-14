using UnityEngine;
using UnityEngine.SceneManagement;

public class Victoria : MonoBehaviour
{
    public string tagEnemigo = "Enemigo";
    public GameObject panelVictoria; 
    public DerrotaPorTiempo derrotaScript; 

    private bool gano = false;

    void Update()
    {
        if (gano) return;

        int enemigosVivos = GameObject.FindGameObjectsWithTag(tagEnemigo).Length;

        if (enemigosVivos == 0)
        {
            gano = true;

            if (derrotaScript != null)
            {
                derrotaScript.enabled = false;
            }

            if (panelVictoria != null)
            {
                panelVictoria.SetActive(true);
            }

            Time.timeScale = 0f;
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;

            Debug.Log("¡Ganaste!");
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