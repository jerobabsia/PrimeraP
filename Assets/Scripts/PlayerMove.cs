using UnityEngine;

public class NewMonoBehaviourScript : MonoBehaviour
{
    public CharacterController controlador;

    public float velocidad = 12f;

    public float gravedad = -9.8f;
 

    public Transform EnElPiso;
    public float DistanciaPiso;
    public LayerMask MascaraPiso;

    Vector3 VelocidadAbajo;
    bool EstaEnElPiso;


    void Start()
    {
        
    }

    
    void Update()
    {
        EstaEnElPiso = Physics.CheckSphere(EnElPiso.position, DistanciaPiso, MascaraPiso);

        if (EstaEnElPiso && VelocidadAbajo.y < 0)
        {
            VelocidadAbajo.y = -2f;
        } 


        float x = Input.GetAxis("Horizontal");
        float z = Input.GetAxis("Vertical");


        Vector3 mover = transform.right * x + transform.forward * z;
        controlador.Move(mover * velocidad * Time.deltaTime);

        VelocidadAbajo.y += gravedad * Time.deltaTime;

        controlador.Move(VelocidadAbajo * Time.deltaTime);

    }
}
