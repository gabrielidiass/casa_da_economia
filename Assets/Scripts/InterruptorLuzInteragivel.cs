using System.Collections;
using UnityEngine;

namespace CasaDaEconomia
{
    public class InterruptorLuzInteragivel : MonoBehaviour
    {
        [SerializeField] private Transform tecla;
        [SerializeField] private Light[] luzes;
        [SerializeField] private Renderer[] luminarias;
        [SerializeField] private Material materialLigado;
        [SerializeField] private Material materialDesligado;
        [SerializeField] private Transform exclamacao;
        [SerializeField] private DesafioInicial controlador;

        private Quaternion rotacaoInicialTecla;
        private Vector3 posicaoInicialExclamacao;
        private bool resolvido;
        private Coroutine animacao;

        public bool Resolvido => resolvido;

        private void Awake()
        {
            if (tecla != null)
                rotacaoInicialTecla = tecla.localRotation;
            if (exclamacao != null)
                posicaoInicialExclamacao = exclamacao.localPosition;

            DefinirLuzesAtivas(true);
        }

        private void LateUpdate()
        {
            if (exclamacao != null && exclamacao.gameObject.activeSelf)
                exclamacao.localPosition = posicaoInicialExclamacao +
                    Vector3.up * (Mathf.Sin(Time.time * 3f) * 0.09f);
        }

        public bool TentarDesligar()
        {
            if (resolvido || animacao != null)
                return false;

            animacao = StartCoroutine(Desligar());
            return true;
        }

        private IEnumerator Desligar()
        {
            Quaternion destino = rotacaoInicialTecla * Quaternion.Euler(0f, 0f, -24f);
            const float duracao = 0.30f;
            for (float tempo = 0f; tempo < duracao; tempo += Time.deltaTime)
            {
                float progresso = Mathf.SmoothStep(0f, 1f, tempo / duracao);
                if (tecla != null)
                    tecla.localRotation = Quaternion.Slerp(rotacaoInicialTecla, destino, progresso);
                yield return null;
            }

            if (tecla != null)
                tecla.localRotation = destino;

            DefinirLuzesAtivas(false);
            if (exclamacao != null)
                exclamacao.gameObject.SetActive(false);

            resolvido = true;
            animacao = null;
            controlador?.MostrarPopupLuzesSala();
        }

        private void DefinirLuzesAtivas(bool ativas)
        {
            if (luzes != null)
                foreach (Light luz in luzes)
                    if (luz != null)
                        luz.enabled = ativas;

            Material material = ativas ? materialLigado : materialDesligado;
            if (material == null || luminarias == null)
                return;

            foreach (Renderer luminaria in luminarias)
                if (luminaria != null)
                    luminaria.sharedMaterial = material;
        }
    }
}
