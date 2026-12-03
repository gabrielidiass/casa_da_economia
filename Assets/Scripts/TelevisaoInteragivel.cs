using System.Collections;
using UnityEngine;

namespace CasaDaEconomia
{
    public class TelevisaoInteragivel : MonoBehaviour
    {
        private static readonly int CorTela = Shader.PropertyToID("_Color");
        private static readonly Color AzulDaTela = new Color(0f, 0.3f, 1f);

        [SerializeField] private Renderer[] telaLigada;
        [SerializeField] private Material materialTelaDesligada;
        [SerializeField] private Transform exclamacao;
        [SerializeField] private DesafioInicial controlador;

        private Vector3 posicaoInicialExclamacao;
        private bool resolvida;
        private Coroutine animacao;
        private TelevisaoInteragivel interacaoPrincipal;
        private Light luzDaTela;

        public bool Resolvida => interacaoPrincipal != null ? interacaoPrincipal.resolvida : resolvida;

        private void Awake()
        {
            if (exclamacao != null)
                posicaoInicialExclamacao = exclamacao.localPosition;

            // Componentes antigos na mesma TV compartilham a tela e a luz.
            interacaoPrincipal = GetComponent<TelevisaoInteragivel>();
            if (interacaoPrincipal == this && telaLigada != null && materialTelaDesligada != null)
                LigarTela();
        }

        private void LigarTela()
        {
            var corDaTela = new MaterialPropertyBlock();
            corDaTela.SetColor(CorTela, AzulDaTela);
            foreach (Renderer parteDaTela in telaLigada)
            {
                if (parteDaTela == null)
                    continue;

                Material[] materiais = parteDaTela.sharedMaterials;
                for (int i = 0; i < materiais.Length; i++)
                {
                    parteDaTela.SetPropertyBlock(corDaTela, i);
                    materiais[i] = materialTelaDesligada;
                }
                parteDaTela.sharedMaterials = materiais;

                if (luzDaTela == null)
                    CriarLuzDaTela(parteDaTela.bounds.center);
            }
        }

        private void CriarLuzDaTela(Vector3 centroDaTela)
        {
            Vector3 frente = Vector3.ProjectOnPlane(centroDaTela - transform.position, Vector3.up).normalized;
            var objetoLuz = new GameObject("Luz da tela da TV");
            objetoLuz.transform.SetParent(transform, false);
            objetoLuz.transform.position = centroDaTela + frente * 0.35f;

            luzDaTela = objetoLuz.AddComponent<Light>();
            luzDaTela.type = LightType.Point;
            luzDaTela.color = new Color(0.55f, 0.78f, 1f);
            luzDaTela.intensity = 6.4f;
            luzDaTela.range = 4f;
            luzDaTela.renderMode = LightRenderMode.ForcePixel;
        }

        private void LateUpdate()
        {
            if (exclamacao != null && exclamacao.gameObject.activeSelf)
            {
                Vector3 posicaoInicial = exclamacao.parent != null
                    ? exclamacao.parent.TransformPoint(posicaoInicialExclamacao)
                    : posicaoInicialExclamacao;
                exclamacao.position = posicaoInicial + Vector3.up * (Mathf.Sin(Time.time * 3f) * 0.09f);
            }
        }

        public bool TentarDesligar()
        {
            if (interacaoPrincipal != null && interacaoPrincipal != this)
                return interacaoPrincipal.TentarDesligar();

            if (resolvida || animacao != null)
                return false;

            animacao = StartCoroutine(Desligar());
            return true;
        }

        private IEnumerator Desligar()
        {
            yield return null;
            if (telaLigada != null && materialTelaDesligada != null)
            {
                foreach (Renderer parteDaTela in telaLigada)
                {
                    if (parteDaTela != null)
                    {
                        int quantidadeDeMateriais = parteDaTela.sharedMaterials.Length;
                        for (int i = 0; i < quantidadeDeMateriais; i++)
                            parteDaTela.SetPropertyBlock(null, i);
                    }
                }
            }

            if (luzDaTela != null)
                luzDaTela.enabled = false;

            foreach (TelevisaoInteragivel interacao in GetComponents<TelevisaoInteragivel>())
                interacao.exclamacao?.gameObject.SetActive(false);
            resolvida = true;
            animacao = null;
            controlador?.MostrarPopupTelevisao();
        }
    }
}
