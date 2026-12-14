using UnityEngine;
using UnityEngine.AI;
using UnityEngine.UI;

public class Enemigo : MonoBehaviour
{
    NavMeshAgent agente;
    public Transform Player;
    public Slider BarraVidaEnemigo;

    [Header("Vida")]
    public float vidaMaxima = 100f;
    private float vidaActual;

    private void Start()
    {
        agente = GetComponent<NavMeshAgent>();
        vidaActual = vidaMaxima;

        if (BarraVidaEnemigo != null)
        {
            BarraVidaEnemigo.minValue = 0f;
            BarraVidaEnemigo.maxValue = vidaMaxima;
            BarraVidaEnemigo.value = vidaActual;
        }
    }

    private void Update()
    {
        if (BarraVidaEnemigo != null)
        {
            BarraVidaEnemigo.value = vidaActual;
        }

        if (Player != null && agente != null)
        {
            agente.destination = Player.position;
        }
    }

    public void RecibirDanio(float cantidad)
    {
        vidaActual -= cantidad;
        vidaActual = Mathf.Clamp(vidaActual, 0f, vidaMaxima); //para que la vida y la barra no muestren números negativos ni mayores al máximo
        Debug.Log($"{gameObject.name} recibió {cantidad} de daño. Vida restante: {vidaActual}");

        if (BarraVidaEnemigo != null)
        {
            BarraVidaEnemigo.value = vidaActual;
        }

        if (vidaActual <= 0f)
        {
            Destroy(gameObject);
        }
    }
}