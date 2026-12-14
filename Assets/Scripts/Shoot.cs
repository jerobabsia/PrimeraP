using UnityEngine;

public class Shoot : MonoBehaviour
{
    public Transform PuntoDisparo;
    public GameObject Bala;
    public float FuerzaDisparo = 40f;
    public float CadenciaDisparo = 0.5f;

    private float TiempoSiguienteDisparo = 0f;

    private AudioSource audioSource;
    public AudioClip disparoSound;
    public ParticleSystem efectoDisparo;

    private void Start()
    {
        audioSource = GetComponent<AudioSource>();
    }

    void Update()
    {
        if (Input.GetButton("Fire1") && Time.time >= TiempoSiguienteDisparo)
        {
            audioSource.PlayOneShot(disparoSound); // reproduce el sonido de disparo

            if (efectoDisparo != null)
            {
                efectoDisparo.Play(); // activa el destello al disparar
            }

            TiempoSiguienteDisparo = Time.time + CadenciaDisparo;

            GameObject newBala = Instantiate(Bala, PuntoDisparo.position, PuntoDisparo.rotation);

            if (newBala.TryGetComponent<Rigidbody>(out Rigidbody rb))
            {
                rb.AddForce(PuntoDisparo.forward * FuerzaDisparo, ForceMode.Impulse);
            }

            Destroy(newBala, 4f);
        }
    }
}