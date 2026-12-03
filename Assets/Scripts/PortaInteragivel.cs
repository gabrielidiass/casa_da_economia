using System.Collections;
using UnityEngine;

namespace CasaDaEconomia
{
    public class PortaInteragivel : MonoBehaviour
    {
        [SerializeField] private bool requerTorneiraFechada;
        [SerializeField] private float anguloAbertura = -100f;
        [SerializeField] private float duracao = 0.85f;

        private Quaternion rotacaoFechada;
        private bool aberta;
        private Coroutine animacao;

        public bool RequerTorneiraFechada => requerTorneiraFechada;
        public bool Aberta => aberta;

        private void Awake()
        {
            rotacaoFechada = transform.localRotation;
        }

        public void Configurar(bool requerTorneira, float novoAngulo = -100f)
        {
            requerTorneiraFechada = requerTorneira;
            anguloAbertura = novoAngulo;
        }

        public bool TentarAlternar(bool torneiraFechada)
        {
            if (requerTorneiraFechada && !torneiraFechada)
                return false;
            if (animacao != null)
                return true;

            aberta = !aberta;
            animacao = StartCoroutine(Animar(aberta ? anguloAbertura : 0f));
            return true;
        }

        private IEnumerator Animar(float anguloDestino)
        {
            Quaternion origem = transform.localRotation;
            Quaternion destino = rotacaoFechada * Quaternion.Euler(0f, 0f, anguloDestino);
            for (float tempo = 0f; tempo < duracao; tempo += Time.deltaTime)
            {
                float progresso = Mathf.SmoothStep(0f, 1f, tempo / duracao);
                transform.localRotation = Quaternion.Slerp(origem, destino, progresso);
                yield return null;
            }

            transform.localRotation = destino;
            animacao = null;
        }
    }
}
