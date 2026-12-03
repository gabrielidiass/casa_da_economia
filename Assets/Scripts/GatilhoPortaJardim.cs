using UnityEngine;

namespace CasaDaEconomia
{
    public sealed class GatilhoPortaJardim : MonoBehaviour
    {
        private JogadorPrimeiraPessoa jogador;
        private DesafioInicial desafio;

        internal static void Criar(Collider colisorPorta, JogadorPrimeiraPessoa jogador, DesafioInicial desafio)
        {
            Bounds limites = colisorPorta.bounds;
            var sensor = new GameObject("Gatilho da porta do jardim");
            sensor.transform.position = limites.center;

            var area = sensor.AddComponent<BoxCollider>();
            area.isTrigger = true;
            area.size = limites.size + new Vector3(2f, 0f, 2f);

            var corpo = sensor.AddComponent<Rigidbody>();
            corpo.isKinematic = true;
            corpo.useGravity = false;

            var gatilho = sensor.AddComponent<GatilhoPortaJardim>();
            gatilho.jogador = jogador;
            gatilho.desafio = desafio;
        }

        private void OnTriggerEnter(Collider outro)
        {
            TentarLiberar(outro);
        }

        private void OnTriggerStay(Collider outro)
        {
            TentarLiberar(outro);
        }

        private void OnTriggerExit(Collider outro)
        {
            if (outro.gameObject == jogador.gameObject)
                desafio.DefinirProximidadePorta(false);
        }

        private void TentarLiberar(Collider outro)
        {
            if (outro.gameObject == jogador.gameObject)
            {
                desafio.DefinirProximidadePorta(true);
                desafio.LiberarPortaAoAproximar();
            }
        }
    }
}
