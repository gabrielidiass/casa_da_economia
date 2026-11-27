using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public enum EXIOS 
 {
    EXIOS_X, 
    EXIOS_Y, 
    EXIOS_Z
 };

public class AnimacaoR : MonoBehaviour
{
    //public GameObject objeto;
    public int velocidade = 10;


    public EXIOS eixo = EXIOS.EXIOS_X;

    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        float angulo = Time.deltaTime * this.velocidade;
        if(eixo == EXIOS.EXIOS_X)
            this.transform.Rotate(new Vector3(angulo, 0, 0),  Space.World);
        else if(eixo == EXIOS.EXIOS_Y)
            this.transform.Rotate(new Vector3(0, angulo, 0),  Space.World);
        else
            this.transform.Rotate(new Vector3(0, 0, angulo),  Space.World);

        //para translação use:
        //float vel = Time.deltaTime * this.velocidade / 20.0f;
        //this.transform.Translate(new Vector3(0, vel, 0));
    }
}
