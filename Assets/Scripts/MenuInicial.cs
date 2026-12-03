using UnityEngine;

namespace CasaDaEconomia
{
    public class MenuInicial : MonoBehaviour
    {
        [SerializeField] private GameObject painelMenu;
        [SerializeField] private JogadorPrimeiraPessoa jogador;

        private bool aberto = true;

        public bool Aberto => aberto;

        private void Awake()
        {
            if (jogador == null)
                jogador = FindFirstObjectByType<JogadorPrimeiraPessoa>();
        }

        private void Start()
        {
            if (!aberto)
                return;
            painelMenu?.SetActive(true);
            jogador?.DefinirControlesAtivos(false);
            Time.timeScale = 0f;
        }

        private void Update()
        {
            if (aberto && Input.GetKeyDown(KeyCode.E))
                Jogar();
        }

        public void Jogar()
        {
            if (!aberto)
                return;

            aberto = false;
            Time.timeScale = 1f;
            painelMenu?.SetActive(false);
            jogador?.DefinirControlesAtivos(true);
        }
    }
}
