using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;

namespace CasaDaEconomia
{
    [DefaultExecutionOrder(-10)]
    public class MenuPausa : MonoBehaviour
    {
        [SerializeField] private GameObject painel;
        [SerializeField] private MenuInicial menuInicial;
        [SerializeField] private JogadorPrimeiraPessoa jogador;
        [SerializeField] private UnityEngine.UI.Button botaoContinuar;
        [SerializeField] private UnityEngine.UI.Button botaoReiniciar;
        [SerializeField] private UnityEngine.UI.Button botaoSair;

        private bool controlesAnteriores;
        private float escalaAnterior;

        private void Awake()
        {
            botaoContinuar.onClick.AddListener(Continuar);
            botaoReiniciar.onClick.AddListener(Reiniciar);
            botaoSair.onClick.AddListener(Sair);
        }

        private void Update()
        {
            if (menuInicial.Aberto || !Input.GetKeyDown(KeyCode.Escape))
                return;

            if (painel.activeSelf)
                Continuar();
            else
                Pausar();
        }

        private void Pausar()
        {
            controlesAnteriores = jogador.ControlesAtivos;
            escalaAnterior = Time.timeScale;
            jogador.DefinirControlesAtivos(false);
            Time.timeScale = 0f;
            painel.SetActive(true);
            EventSystem.current.SetSelectedGameObject(botaoContinuar.gameObject);
        }

        private void Continuar()
        {
            EventSystem.current.SetSelectedGameObject(null);
            painel.SetActive(false);
            Time.timeScale = escalaAnterior;
            jogador.DefinirControlesAtivos(controlesAnteriores);
        }

        private void Reiniciar()
        {
            AsyncOperation recarga = SceneManager.LoadSceneAsync(gameObject.scene.buildIndex);
            recarga.completed += IniciarPartidaRecarregada;
            painel.SetActive(false);
            enabled = false;
        }

        private static void IniciarPartidaRecarregada(AsyncOperation recarga)
        {
            FindFirstObjectByType<MenuInicial>().Jogar();
        }

        private void Sair()
        {
#if UNITY_EDITOR
            UnityEditor.EditorApplication.ExitPlaymode();
#else
            Application.Quit();
#endif
        }
    }
}
