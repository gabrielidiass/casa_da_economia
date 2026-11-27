

using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.Linq;

public enum ALTERNATIVA
{
    ALTERNATIVA_A,
    ALTERNATIVA_B,
    ALTERNATIVA_C,
    ALTERNATIVA_D
 };

public class QuestaoObjetiva : MonoBehaviour
{
    [SerializeField] private GameObject cameraPlayerCapsule = null;
    [SerializeField] private Canvas canvas = null;
    [SerializeField] private string textoQ = "";
    [SerializeField] private string textoA = "";
    [SerializeField] private string textoB = "";
    [SerializeField] private string textoC = "";
    [SerializeField] private string textoD = "";
    [SerializeField] private ALTERNATIVA resposta = ALTERNATIVA.ALTERNATIVA_A;

    private TMP_Text textoResposta = null;
    private TMP_Text textoQuestao = null;
    private Toggle tg1 = null;
    private Toggle tg2 = null;
    private Toggle tg3 = null;
    private Toggle tg4 = null;

    private ControladorQuestao controladorQ = null;

    private ToggleGroup grupoToggle = null;
    private bool paused = false;
    private bool dentro = false;

    private void Start()
    {
        controladorQ = GetComponentInParent<ControladorQuestao>();

        if (canvas != null)
        {
            textoResposta = canvas.transform.Find("textoResposta")?.GetComponent<TMP_Text>();
            textoQuestao = canvas.transform.Find("textoQuestao")?.GetComponent<TMP_Text>();
            grupoToggle = canvas.transform.Find("grupoToggle")?.GetComponent<ToggleGroup>();
            tg1 = canvas.transform.Find("grupoToggle/tg1")?.GetComponent<Toggle>();
            tg2 = canvas.transform.Find("grupoToggle/tg2")?.GetComponent<Toggle>();
            tg3 = canvas.transform.Find("grupoToggle/tg3")?.GetComponent<Toggle>();
            tg4 = canvas.transform.Find("grupoToggle/tg4")?.GetComponent<Toggle>();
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

            if (tg1 != null)
            {
                tg1.GetComponentInChildren<Text>().text = textoA;
                tg1.isOn = false; //desmarca a opcao
            }
            if (tg2 != null)
            {
                tg2.GetComponentInChildren<Text>().text = textoB;
                tg2.isOn = false;
            }
            if (tg3 != null)
            {
                tg3.GetComponentInChildren<Text>().text = textoC;
                tg3.isOn = false;
            }
            if (tg4 != null)
            {
                tg4.GetComponentInChildren<Text>().text = textoD;
                tg3.isOn = false;
            }
            

            if (textoQuestao != null)
                textoQuestao.text = textoQ;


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

        bool acertou = false;
        if (grupoToggle.AnyTogglesOn())
        {
            Toggle selecionado = grupoToggle.ActiveToggles().FirstOrDefault();
            ALTERNATIVA? res = null;
            if (selecionado == tg1)
                res = ALTERNATIVA.ALTERNATIVA_A;
            else if (selecionado == tg2)
                res = ALTERNATIVA.ALTERNATIVA_B;
            else if (selecionado == tg3)
                res = ALTERNATIVA.ALTERNATIVA_C;
            else if (selecionado == tg4)
                res = ALTERNATIVA.ALTERNATIVA_D;


            if (res.HasValue && res.Value == resposta)
                acertou = true;
            else
                acertou = false;
        }

        
        if (acertou)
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

        if (estado)
        {
            Cursor.visible = true;
            Cursor.lockState = CursorLockMode.None; // Libera e mostra
        }
        else
        {
            Cursor.visible = false;
            Cursor.lockState = CursorLockMode.Locked; // Oculta e trava no centro
        }
    }
}
