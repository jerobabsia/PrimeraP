using UnityEngine;
using UnityEngine.UI;
public class VidaEnemigo : MonoBehaviour
{
    public int Vidaenemigo;
    public Slider BarraVidaEnemigo;



    
    void Update()
    {
       
        BarraVidaEnemigo.value = Vidaenemigo;


    }
}
