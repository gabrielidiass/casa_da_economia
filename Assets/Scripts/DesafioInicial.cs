using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace CasaDaEconomia
{
    public enum TipoInteracaoInicial
    {
        Torneira,
        Porta
    }

    public class InteragivelDesafioInicial : MonoBehaviour
    {
        [SerializeField] private TipoInteracaoInicial tipo;

        public TipoInteracaoInicial Tipo => tipo;

        public void Configurar(TipoInteracaoInicial novoTipo)
        {
            tipo = novoTipo;
        }
    }

    public class DesafioInicial : MonoBehaviour
    {
        private enum Estado
        {
            Pendente,
            FechandoTorneira,
            AvisoEducativo,
            JardimConcluido,
            PortaLiberada,
            PortaAberta
        }

        internal const float AlcanceInteracao = 1f;
        private const float TempoParaEncerrarAposVitoria = 5f;

        [Header("Jogador")]
        [SerializeField] private Camera cameraJogador;
        [SerializeField] private JogadorPrimeiraPessoa jogador;
        [SerializeField] private float anguloInteracao = 70f;

        [Header("Torneira")]
        [SerializeField] private Transform comandoTorneira;
        [SerializeField] private Transform pontoTorneira;
        [SerializeField] private ParticleSystem pingos;
        [SerializeField] private GameObject poca;
        [SerializeField] private Transform exclamacao;

        [Header("Porta")]
        [SerializeField] private Transform portaPrincipal;
        [SerializeField] private GameObject avisoPortaBloqueada;

        [Header("Interface")]
        [SerializeField] private GameObject painelPrompt;
        [SerializeField] private GameObject painelObjetivo;
        [SerializeField] private TMP_Text textoPrompt;
        [SerializeField] private GameObject painelAviso;
        [SerializeField] private TMP_Text mensagemAviso;
        [SerializeField] private Image preenchimentoEconometro;
        [SerializeField] private TMP_Text valorEconometro;

        [Header("Econometro")]
        [SerializeField] private int totalDesafios = 6;

        private Estado estado = Estado.Pendente;
        private Quaternion rotacaoInicialComando;
        private Quaternion rotacaoInicialPorta;
        private Vector3 posicaoInicialExclamacao;
        private Coroutine animacaoPorta;
        private bool popupEducativoSecundarioAberto;
        private int desafiosResolvidos;
        private bool vitoriaMostrada;
        private bool jogadorPertoDaPorta;

        private static readonly Color Vermelho = new Color(0.86f, 0.18f, 0.16f);
        private static readonly Color Laranja = new Color(0.96f, 0.50f, 0.10f);
        private static readonly Color Verde = new Color(0.18f, 0.70f, 0.34f);

        public bool PortaPrincipalLiberada => estado == Estado.PortaLiberada || estado == Estado.PortaAberta;

        private void Awake()
        {
            if (comandoTorneira != null)
            {
                rotacaoInicialComando = comandoTorneira.localRotation;
                if (pontoTorneira != null && pontoTorneira.TryGetComponent(out BoxCollider areaTorneira))
                {
                    Vector3 posicaoLocal = pontoTorneira.InverseTransformPoint(comandoTorneira.position);
                    areaTorneira.center = new Vector3(posicaoLocal.x, areaTorneira.center.y, posicaoLocal.z);
                }
            }
            if (portaPrincipal != null)
            {
                rotacaoInicialPorta = portaPrincipal.localRotation;
                Collider colisorPorta = portaPrincipal.GetComponentInChildren<Collider>();
                if (colisorPorta != null && jogador != null)
                    GatilhoPortaJardim.Criar(colisorPorta, jogador, this);
            }
            if (exclamacao != null)
                posicaoInicialExclamacao = exclamacao.localPosition;

            painelPrompt?.SetActive(false);
            painelAviso?.SetActive(false);
            AtualizarEconometro(0f, Vermelho);
        }

        private void Update()
        {
            if (vitoriaMostrada || Time.timeScale == 0f)
                return;

            if (popupEducativoSecundarioAberto)
            {
                painelPrompt?.SetActive(false);
                if (Input.GetKeyDown(KeyCode.E))
                    FecharPopupEducativoSecundario();
                return;
            }

            if (estado == Estado.AvisoEducativo)
            {
                painelPrompt?.SetActive(false);
                if (Input.GetKeyDown(KeyCode.E))
                    ConfirmarAviso();
                return;
            }

            AtualizarPrompt();
        }

        private void LateUpdate()
        {
            if (exclamacao != null && exclamacao.gameObject.activeSelf)
                exclamacao.localPosition = posicaoInicialExclamacao + Vector3.up * (Mathf.Sin(Time.time * 3f) * 0.09f);
        }

        public bool TentarInteragir()
        {
            TorneiraInternaInteragivel torneiraInterna = ObterTorneiraInternaAlvo();
            if (torneiraInterna != null && !torneiraInterna.Resolvida)
                return torneiraInterna.TentarFechar();

            InterruptorLuzInteragivel interruptor = ObterInterruptorLuzAlvo();
            if (interruptor != null && !interruptor.Resolvido)
                return interruptor.TentarDesligar();

            TelevisaoInteragivel televisao = ObterTelevisaoAlvo();
            if (televisao != null && !televisao.Resolvida)
                return televisao.TentarDesligar();

            InteragivelDesafioInicial alvo = ObterAlvo();
            if (alvo == null)
                return false;

            if (alvo.Tipo == TipoInteracaoInicial.Torneira && estado == Estado.Pendente)
            {
                StartCoroutine(FecharTorneira());
                return true;
            }

            if (alvo.Tipo == TipoInteracaoInicial.Porta && estado == Estado.PortaLiberada)
            {
                if (animacaoPorta == null)
                    animacaoPorta = StartCoroutine(AbrirPorta());
                return true;
            }

            return false;
        }

        private TorneiraInternaInteragivel ObterTorneiraInternaAlvo()
        {
            if (cameraJogador == null)
                return null;

            Ray raio = new Ray(cameraJogador.transform.position, cameraJogador.transform.forward);
            if (!Physics.Raycast(raio, out RaycastHit acerto, AlcanceInteracao, Physics.DefaultRaycastLayers,
                    QueryTriggerInteraction.Ignore))
                return null;

            return acerto.collider.GetComponentInParent<TorneiraInternaInteragivel>();
        }

        private InterruptorLuzInteragivel ObterInterruptorLuzAlvo()
        {
            if (cameraJogador == null)
                return null;

            Ray raio = new Ray(cameraJogador.transform.position, cameraJogador.transform.forward);
            if (!Physics.Raycast(raio, out RaycastHit acerto, AlcanceInteracao, Physics.DefaultRaycastLayers,
                    QueryTriggerInteraction.Ignore))
                return null;

            return acerto.collider.GetComponentInParent<InterruptorLuzInteragivel>();
        }

        private TelevisaoInteragivel ObterTelevisaoAlvo()
        {
            if (cameraJogador == null)
                return null;

            Ray raio = new Ray(cameraJogador.transform.position, cameraJogador.transform.forward);
            if (Physics.Raycast(raio, out RaycastHit acerto, AlcanceInteracao, Physics.DefaultRaycastLayers,
                    QueryTriggerInteraction.Ignore))
            {
                TelevisaoInteragivel alvoPorRaycast = acerto.collider.GetComponentInParent<TelevisaoInteragivel>();
                if (alvoPorRaycast != null)
                    return alvoPorRaycast;
            }

            TelevisaoInteragivel televisao = FindFirstObjectByType<TelevisaoInteragivel>();
            if (televisao == null)
                return null;

            Vector3 direcao = televisao.transform.position - cameraJogador.transform.position;
            if (direcao.magnitude > AlcanceInteracao ||
                Vector3.Angle(cameraJogador.transform.forward, direcao) > anguloInteracao)
                return null;
            return televisao;
        }

        private InteragivelDesafioInicial ObterAlvo()
        {
            if (cameraJogador == null)
                return null;

            Ray raio = new Ray(cameraJogador.transform.position, cameraJogador.transform.forward);
            if (Physics.Raycast(raio, out RaycastHit acerto, AlcanceInteracao, Physics.DefaultRaycastLayers,
                    QueryTriggerInteraction.Ignore))
            {
                InteragivelDesafioInicial interagivel = acerto.collider.GetComponentInParent<InteragivelDesafioInicial>();
                if (interagivel != null && interagivel.Tipo == TipoInteracaoInicial.Porta)
                    return interagivel;
            }

            InteragivelDesafioInicial maisProximo = null;
            float menorDistancia = float.MaxValue;
            ConsiderarAlvoPorProximidade(pontoTorneira, comandoTorneira, ref maisProximo, ref menorDistancia);
            ConsiderarAlvoPorProximidade(portaPrincipal, portaPrincipal, ref maisProximo, ref menorDistancia);
            return maisProximo;
        }

        private void ConsiderarAlvoPorProximidade(Transform alvo, Transform pontoInteracao,
            ref InteragivelDesafioInicial maisProximo, ref float menorDistancia)
        {
            if (alvo == null || pontoInteracao == null)
                return;

            Vector3 direcao = pontoInteracao.position - cameraJogador.transform.position;
            float distancia = direcao.magnitude;
            if (distancia > AlcanceInteracao || distancia >= menorDistancia)
                return;
            if (Vector3.Angle(cameraJogador.transform.forward, direcao) > anguloInteracao)
                return;

            InteragivelDesafioInicial interagivel = alvo.GetComponent<InteragivelDesafioInicial>();
            if (interagivel == null)
                return;
            maisProximo = interagivel;
            menorDistancia = distancia;
        }

        private void AtualizarPrompt()
        {
            if (jogadorPertoDaPorta && estado == Estado.Pendente && painelPrompt != null && textoPrompt != null)
            {
                painelPrompt.SetActive(true);
                textoPrompt.text = "Passagem bloqueada, complete o desafio inicial";
                return;
            }

            TorneiraInternaInteragivel torneiraInterna = ObterTorneiraInternaAlvo();
            if (torneiraInterna != null && !torneiraInterna.Resolvida)
            {
                painelPrompt?.SetActive(true);
                if (textoPrompt != null)
                    textoPrompt.text = "E  PARA FECHAR A TORNEIRA";
                return;
            }

            InterruptorLuzInteragivel interruptor = ObterInterruptorLuzAlvo();
            if (interruptor != null && !interruptor.Resolvido)
            {
                painelPrompt?.SetActive(true);
                if (textoPrompt != null)
                    textoPrompt.text = "E  PARA DESLIGAR A LUZ";
                return;
            }

            TelevisaoInteragivel televisao = ObterTelevisaoAlvo();
            if (televisao != null && !televisao.Resolvida)
            {
                painelPrompt?.SetActive(true);
                if (textoPrompt != null)
                    textoPrompt.text = "Aperte E para desligar a Televis\u00e3o";
                return;
            }

            InteragivelDesafioInicial alvo = ObterAlvo();
            if (textoPrompt == null || painelPrompt == null)
            {
                painelPrompt?.SetActive(false);
                return;
            }

            string mensagem = null;
            if (alvo != null && alvo.Tipo == TipoInteracaoInicial.Torneira && estado == Estado.Pendente)
                mensagem = "E  PARA FECHAR A TORNEIRA";
            else if ((alvo != null && alvo.Tipo == TipoInteracaoInicial.Porta) || MirandoPortaPrincipal())
            {
                if (estado == Estado.PortaLiberada)
                    mensagem = "E  PARA ABRIR";
                else if (estado != Estado.PortaAberta && estado != Estado.JardimConcluido)
                    mensagem = "FECHE A TORNEIRA PARA LIBERAR A PORTA";
            }

            painelPrompt.SetActive(!string.IsNullOrEmpty(mensagem));
            textoPrompt.text = mensagem ?? string.Empty;
        }

        private bool MirandoPortaPrincipal()
        {
            if (cameraJogador == null || portaPrincipal == null)
                return false;

            Ray raio = new Ray(cameraJogador.transform.position, cameraJogador.transform.forward);
            return Physics.Raycast(raio, out RaycastHit acerto, AlcanceInteracao, Physics.DefaultRaycastLayers,
                       QueryTriggerInteraction.Ignore) && acerto.collider.transform.IsChildOf(portaPrincipal);
        }

        private IEnumerator FecharTorneira()
        {
            estado = Estado.FechandoTorneira;
            jogador?.DefinirControlesAtivos(false);
            painelPrompt?.SetActive(false);

            Quaternion destino = rotacaoInicialComando * Quaternion.Euler(0f, 0f, -90f);
            float duracao = 0.65f;
            for (float tempo = 0f; tempo < duracao; tempo += Time.deltaTime)
            {
                float t = Mathf.SmoothStep(0f, 1f, tempo / duracao);
                if (comandoTorneira != null)
                    comandoTorneira.localRotation = Quaternion.Slerp(rotacaoInicialComando, destino, t);
                yield return null;
            }
            if (comandoTorneira != null)
                comandoTorneira.localRotation = destino;

            if (pingos != null)
                pingos.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
            poca?.SetActive(false);
            painelObjetivo?.SetActive(false);
            if (exclamacao != null)
                exclamacao.gameObject.SetActive(false);

            RegistrarDesafioResolvido();

            estado = Estado.AvisoEducativo;
            painelAviso?.SetActive(true);
        }

        public void ConfirmarAviso()
        {
            if (estado != Estado.AvisoEducativo)
                return;

            estado = Estado.JardimConcluido;
            painelAviso?.SetActive(false);
            jogador?.DefinirControlesAtivos(true);
        }

        internal void LiberarPortaAoAproximar()
        {
            if (estado != Estado.JardimConcluido)
                return;

            estado = Estado.PortaLiberada;
            avisoPortaBloqueada?.SetActive(false);
        }

        internal void DefinirProximidadePorta(bool perto)
        {
            jogadorPertoDaPorta = perto;
        }

        public void MostrarPopupTorneiraInterna()
        {
            RegistrarDesafioResolvido();
            MostrarPopupEducativoSecundario("Parabéns, você está prevenindo o desperdício de água!");
        }

        public void MostrarPopupLuzesSala()
        {
            RegistrarDesafioResolvido();
            MostrarPopupEducativoSecundario(
                "Luzes ligadas desnecessariamente elevam o consumo de eletricidade da residência. " +
                "Desligue-as quando não estiver usando para evitar o desperdício.");
        }

        public void MostrarPopupTelevisao()
        {
            RegistrarDesafioResolvido();
            MostrarPopupEducativoSecundario(
                "Desligue eletrodom\u00e9sticos sem uso no momento, eles s\u00e3o uma das principais causas de desperd\u00edcio de eletricidade");
        }

        private void MostrarPopupEducativoSecundario(string mensagem)
        {
            popupEducativoSecundarioAberto = true;
            if (mensagemAviso != null)
                mensagemAviso.text = mensagem;
            painelAviso?.SetActive(true);
            jogador?.DefinirControlesAtivos(false);
        }

        private void FecharPopupEducativoSecundario()
        {
            popupEducativoSecundarioAberto = false;
            painelAviso?.SetActive(false);
            jogador?.DefinirControlesAtivos(true);
        }

        public void RegistrarDesafioResolvido()
        {
            desafiosResolvidos = Mathf.Min(desafiosResolvidos + 1, totalDesafios);
            StartCoroutine(EvoluirEconometro());
        }

        private IEnumerator EvoluirEconometro()
        {
            const float duracao = 1.35f;
            float valorInicial = preenchimentoEconometro != null ? preenchimentoEconometro.fillAmount : 0f;
            float valorFinal = totalDesafios > 0 ? (float)desafiosResolvidos / totalDesafios : 1f;
            for (float tempo = 0f; tempo < duracao; tempo += Time.deltaTime)
            {
                float t = Mathf.SmoothStep(0f, 1f, tempo / duracao);
                float valor = Mathf.Lerp(valorInicial, valorFinal, t);
                AtualizarEconometro(valor, CorDoEconometro(valor));
                yield return null;
            }

            AtualizarEconometro(valorFinal, CorDoEconometro(valorFinal));
            if (valorFinal >= 1f && !vitoriaMostrada)
                StartCoroutine(EncerrarAposVitoria());
        }

        private IEnumerator EncerrarAposVitoria()
        {
            vitoriaMostrada = true;
            painelPrompt?.SetActive(false);
            painelAviso?.transform.Find("Cartao/Continuar")?.gameObject.SetActive(false);
            MostrarPopupEducativoSecundario(
                $"Você ganhou! Sua casa agora economiza água e energia.\nO jogo fechará em {TempoParaEncerrarAposVitoria:0} segundos.");

            yield return new WaitForSeconds(TempoParaEncerrarAposVitoria);

#if UNITY_EDITOR
            UnityEditor.EditorApplication.ExitPlaymode();
#else
            Application.Quit();
#endif
        }

        private Color CorDoEconometro(float valor)
        {
            return valor < 0.5f
                ? Color.Lerp(Vermelho, Laranja, valor / 0.5f)
                : Color.Lerp(Laranja, Verde, (valor - 0.5f) / 0.5f);
        }

        private void AtualizarEconometro(float valor, Color cor)
        {
            if (preenchimentoEconometro != null)
            {
                preenchimentoEconometro.fillAmount = valor;
                preenchimentoEconometro.color = cor;
            }
            if (valorEconometro != null)
                valorEconometro.text = $"{Mathf.RoundToInt(valor * 100f)}%";
        }

        private IEnumerator AbrirPorta()
        {
            estado = Estado.PortaAberta;
            painelPrompt?.SetActive(false);
            avisoPortaBloqueada?.SetActive(false);
            Quaternion destino = rotacaoInicialPorta * Quaternion.Euler(0f, 0f, -100f);
            const float duracao = 0.85f;
            for (float tempo = 0f; tempo < duracao; tempo += Time.deltaTime)
            {
                float t = Mathf.SmoothStep(0f, 1f, tempo / duracao);
                if (portaPrincipal != null)
                    portaPrincipal.localRotation = Quaternion.Slerp(rotacaoInicialPorta, destino, t);
                yield return null;
            }
            if (portaPrincipal != null)
                portaPrincipal.localRotation = destino;
            animacaoPorta = null;
        }
    }
}
