

using UnityEngine;
using UnityEngine.UI;
using TMPro;


public class QuestaoInput : MonoBehaviour
{
    [SerializeField] private GameObject cameraPlayerCapsule = null;
    [SerializeField] private Canvas canvas = null;
    [SerializeField] private float resposta = 0;
    [SerializeField] private string expressao = "";

    private TMP_Text textoResposta = null;
    private TMP_Text textoQuestao = null;
    private TMP_InputField campoTexto = null;

    private ControladorQuestao controladorQ = null;
    

    private bool paused = false;
    private bool dentro = false;

    private void Start()
    {
        controladorQ = GetComponentInParent<ControladorQuestao>();

        if (canvas != null)
        {
            textoResposta = canvas.transform.Find("textoResposta")?.GetComponent<TMP_Text>();
            textoQuestao = canvas.transform.Find("textoQuestao")?.GetComponent<TMP_Text>();
            campoTexto = canvas.transform.Find("InputField")?.GetComponent<TMP_InputField>();
            Button btnFechar = canvas.transform.Find("btnFechar")?.GetComponent<Button>();
            if (btnFechar != null)
                btnFechar.onClick.AddListener(OnBtnFechar);
            Button btnResponder = canvas.transform.Find("btnResponder")?.GetComponent<Button>();
            if (btnResponder != null)
                btnResponder.onClick.AddListener(OnBtnResponder);
            
            
        }
        pause(false);
    }


    private void OnTriggerEnter(Collider obj)
    {
        // Debug.Log("Aqui, entrou na trigger! " + this.gameObject.name);
        // Debug.Log(this.gameObject.tag + ", " + obj.gameObject.name + ", " + obj.gameObject.tag);
        if (!dentro && this.gameObject.tag == "questao" && obj.gameObject.name == "PlayerCapsule" && obj.gameObject.tag == "Player")
        {
            // Debug.Log("Aqui#\n");

            if (textoResposta != null)
                textoResposta.text = "";

            if (campoTexto != null)
            {
                campoTexto.text = "";
                campoTexto.DeactivateInputField(); //retira o foco deste elemento.
                //campoTexto.Select(); //foco                
                //campoTexto.ActivateInputField();
            }

            if(textoQuestao!=null)
                textoQuestao.text = "Qual o valor da expressão \""+ expressao +"\" ?";


            //aqui você pode gerar uma expressão com números aleatótios
            dentro = true;
            pause(true);
        }

    }

    private void OnTriggerExit(Collider obj)
    {
        if (obj.gameObject.name == "PlayerCapsule" && obj.gameObject.tag == "Player")
        {
            dentro = false;
            pause(false);
        }
    }

    public void OnBtnFechar()
    {
        if (!dentro || !paused)
            return;

        pause(false);
    }

    public void OnBtnResponder()
    {
        if (!dentro || !paused)
            return;

        float valor;
        string texto = "";

        if (campoTexto != null)
            texto = campoTexto.text;
        texto = texto.Replace(",", "."); //substituir vírgula por ponto

        if (float.TryParse(texto, out valor))
        {
            if (valor == resposta)
            {
                if (textoResposta != null)
                {
                    textoResposta.text = "Parabéns, a resposta está correta!";
                    textoResposta.color = new Color32(34, 177, 76, 255);
                }

                if (controladorQ != null)
                    controladorQ.RegistrarResposta(this.gameObject.name, true);

            }
            else
            {
                if (textoResposta != null)
                {
                    textoResposta.text = "Resposta incorreta. Tente novamente!";
                    textoResposta.color = new Color32(237, 28, 36, 255);
                }
                if (controladorQ != null)
                    controladorQ.RegistrarResposta(this.gameObject.name, false);
            }

        }
        else
        {
            if (textoResposta != null)
            {
                textoResposta.text = "O número digitádo é inválido!";
                textoResposta.color = new Color32(237, 28, 36, 255);
            }
            if (controladorQ != null)
                controladorQ.RegistrarResposta(this.gameObject.name, false);
        }


        if (controladorQ != null)
            controladorQ.GetAcertos();
    }

      
    public void pause(bool estado)
    {

        if (canvas != null)
            canvas.rootCanvas.enabled = estado;

        paused = estado;
        Time.timeScale = estado ? 0f : 1f;

        if (cameraPlayerCapsule != null)
            cameraPlayerCapsule.SetActive(!estado); // desativa o controle da câmera

        if (estado){
            Cursor.visible = true;
            Cursor.lockState = CursorLockMode.None; // Libera e mostra
        }
        else{
            Cursor.visible = false;
            Cursor.lockState = CursorLockMode.Locked; // Oculta e trava no centro
        }
    }
}
