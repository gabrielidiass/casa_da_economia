using UnityEngine;

namespace CasaDaEconomia
{
    [RequireComponent(typeof(CharacterController))]
    public class JogadorPrimeiraPessoa : MonoBehaviour
    {
        [SerializeField] private Transform cameraJogador;
        [SerializeField] private BracosPrimeiraPessoa bracos;
        [SerializeField] private DesafioInicial desafioInicial;
        [SerializeField] private float velocidade = 4f;
        [SerializeField] private float velocidadeOlhar = 2f;
        [SerializeField] private float gravidade = -20f;
        [SerializeField] private float alturaPulo = 1.1f;

        private CharacterController controlador;
        private float rotacaoVertical;
        private float velocidadeVertical;
        private bool controlesAtivos = true;

        public bool ControlesAtivos => controlesAtivos;

        private void Awake()
        {
            controlador = GetComponent<CharacterController>();
            if (cameraJogador != null && cameraJogador.parent == transform)
                cameraJogador.localPosition = new Vector3(0f, cameraJogador.localPosition.y, 0f);

            Cursor.lockState = CursorLockMode.Locked;
            Cursor.visible = false;
        }

        private void Update()
        {
            if (!controlesAtivos)
                return;

            Olhar();
            Mover();

            if (Input.GetKeyDown(KeyCode.E))
            {
                if (TentarInteragirComPorta() || (desafioInicial != null && desafioInicial.TentarInteragir()))
                    bracos?.Interagir();
            }
        }

        public void DefinirControlesAtivos(bool ativos)
        {
            controlesAtivos = ativos;
            Cursor.lockState = ativos ? CursorLockMode.Locked : CursorLockMode.None;
            Cursor.visible = !ativos;
        }

        private bool TentarInteragirComPorta()
        {
            if (cameraJogador == null)
                return false;

            Ray raio = new Ray(cameraJogador.position, cameraJogador.forward);
            if (!Physics.Raycast(raio, out RaycastHit acerto, 4.2f, Physics.DefaultRaycastLayers,
                    QueryTriggerInteraction.Ignore))
                return false;

            PortaInteragivel porta = acerto.collider.GetComponentInParent<PortaInteragivel>();
            if (porta == null || (porta.RequerTorneiraFechada && acerto.distance > DesafioInicial.AlcanceInteracao))
                return false;

            return porta.TentarAlternar(desafioInicial != null && desafioInicial.PortaPrincipalLiberada);
        }

        private void Olhar()
        {
            float horizontal = Input.GetAxis("Mouse X") * velocidadeOlhar;
            float vertical = Input.GetAxis("Mouse Y") * velocidadeOlhar;
            rotacaoVertical = Mathf.Clamp(rotacaoVertical - vertical, -80f, 80f);
            cameraJogador.localRotation = Quaternion.Euler(rotacaoVertical, 0f, 0f);
            transform.Rotate(Vector3.up * horizontal);
        }

        private void Mover()
        {
            Vector3 entrada = new Vector3(Input.GetAxisRaw("Horizontal"), 0f, Input.GetAxisRaw("Vertical"));
            Vector3 movimento = transform.TransformDirection(Vector3.ClampMagnitude(entrada, 1f)) * velocidade;

            if (controlador.isGrounded)
            {
                velocidadeVertical = -2f;
                if (Input.GetButtonDown("Jump"))
                    velocidadeVertical = Mathf.Sqrt(alturaPulo * -2f * gravidade);
            }
            else
            {
                velocidadeVertical += gravidade * Time.deltaTime;
            }

            movimento.y = velocidadeVertical;
            controlador.Move(movimento * Time.deltaTime);
        }
    }
}
