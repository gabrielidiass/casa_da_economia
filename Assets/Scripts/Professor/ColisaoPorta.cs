using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ColisaoPorta : MonoBehaviour
{
    
    public GameObject objetoPorta = null;
    public int tempoPortaAutomatica = 5;

    private Animator controladorAnim = null;
    

    private void Start() {
        //https://docs.unity3d.com/ScriptReference/GameObject.GetComponent.html    
       
        //pegar o componente do objeto do tipo Animator
        if(objetoPorta!=null)
            controladorAnim = objetoPorta.GetComponent<Animator>();

    }
    // Update is called once per frame
    private void Update()
    {
        
       
    }


    IEnumerator AbrirFechar()
    {

        if(!controladorAnim.GetBool("open") ) //porta fechada ?
        {
            controladorAnim.SetBool("open", true); //abrir a porta
            yield return new WaitForSeconds(tempoPortaAutomatica); //esperar 5 segundos
            controladorAnim.SetBool("open", false); //fechar a porta
        }
    }


    //trigger
    private void OnTriggerEnter(Collider obj)
    {

        //Debug.Log("Enter -> Trigger do objeto "+ this.name + " e foi acionada por " + obj.gameObject.name);

        if(controladorAnim == null)
        {
            Debug.LogWarning("Adicione um objeto que possua Animator " + this.name + "!");
            return;
        }

                 
        StartCoroutine(AbrirFechar());
    }

}
