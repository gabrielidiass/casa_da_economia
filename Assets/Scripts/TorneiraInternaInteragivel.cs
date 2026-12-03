using System.Collections;
using UnityEngine;

namespace CasaDaEconomia
{
    public class TorneiraInternaInteragivel : MonoBehaviour
    {
        [SerializeField] private Transform comando;
        [SerializeField] private ParticleSystem pingos;
        [SerializeField] private GameObject poca;
        [SerializeField] private Transform exclamacao;
        [SerializeField] private DesafioInicial controlador;

        private Quaternion rotacaoInicialComando;
        private Vector3 posicaoInicialExclamacao;
        private bool resolvida;
        private Coroutine animacao;

        public bool Resolvida => resolvida;

        private void Awake()
        {
            if (comando != null)
                rotacaoInicialComando = comando.localRotation;
            if (exclamacao != null)
                posicaoInicialExclamacao = exclamacao.localPosition;
        }

        private void LateUpdate()
        {
            if (exclamacao != null && exclamacao.gameObject.activeSelf)
                exclamacao.localPosition = posicaoInicialExclamacao +
                    Vector3.up * (Mathf.Sin(Time.time * 3f) * 0.09f);
        }

        public bool TentarFechar()
        {
            if (resolvida || animacao != null)
                return false;

            animacao = StartCoroutine(Fechar());
            return true;
        }

        private IEnumerator Fechar()
        {
            Quaternion destino = rotacaoInicialComando * Quaternion.Euler(0f, 0f, -90f);
            const float duracao = 0.65f;
            for (float tempo = 0f; tempo < duracao; tempo += Time.deltaTime)
            {
                float progresso = Mathf.SmoothStep(0f, 1f, tempo / duracao);
                if (comando != null)
                    comando.localRotation = Quaternion.Slerp(rotacaoInicialComando, destino, progresso);
                yield return null;
            }

            if (comando != null)
                comando.localRotation = destino;
            if (pingos != null)
                pingos.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);

            poca?.SetActive(false);
            if (exclamacao != null)
                exclamacao.gameObject.SetActive(false);

            resolvida = true;
            animacao = null;
            controlador?.MostrarPopupTorneiraInterna();
        }
    }
}
