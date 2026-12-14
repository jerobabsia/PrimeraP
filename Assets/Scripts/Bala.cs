using UnityEngine;

public class Bala : MonoBehaviour
{
    public float daño = 25f;
    public float tiempoVida = 4f;
    public float tiempoColision = 0.05f;

    private float tiempoNacimiento;

    private void Start()
    {
        tiempoNacimiento = Time.time;
        Destroy(gameObject, tiempoVida);
    }

    private void OnCollisionEnter(Collision collision)
    {
        
        if (Time.time - tiempoNacimiento < tiempoColision) return;

        
        if (collision.gameObject.CompareTag("Player") || collision.transform.root.CompareTag("Player"))
        {
            return;
        }

        Enemigo enemigo = collision.gameObject.GetComponentInParent<Enemigo>();
        if (enemigo != null)
        {
            enemigo.RecibirDanio(daño);
        }

        Destroy(gameObject);
    }
}