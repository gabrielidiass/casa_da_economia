using System.Collections;
using UnityEngine;

namespace CasaDaEconomia
{
    public class BracosPrimeiraPessoa : MonoBehaviour
    {
        [SerializeField] private Transform bracos;
        [SerializeField] private float duracaoAcao = 0.35f;
        [SerializeField] private float distanciaAcao = 0.18f;
        private Coroutine acao;
        private Vector3 posicaoInicial;
        private Quaternion rotacaoInicial;

        private void Awake()
        {
            if (bracos != null)
            {
                posicaoInicial = bracos.localPosition;
                rotacaoInicial = bracos.localRotation;
            }
        }

        public void Interagir()
        {
            if (bracos == null)
                return;
            if (acao != null)
                StopCoroutine(acao);
            acao = StartCoroutine(AnimarInteracao());
        }

        private IEnumerator AnimarInteracao()
        {
            float tempo = 0f;
            while (tempo < duracaoAcao)
            {
                tempo += Time.deltaTime;
                float fase = Mathf.Clamp01(tempo / duracaoAcao);
                float impulso = Mathf.Sin(fase * Mathf.PI);
                bracos.localPosition = posicaoInicial + Vector3.forward * (distanciaAcao * impulso);
                bracos.localRotation = rotacaoInicial * Quaternion.Euler(impulso * 12f, 0f, 0f);
                yield return null;
            }
            bracos.localPosition = posicaoInicial;
            bracos.localRotation = rotacaoInicial;
            acao = null;
        }
    }
}
