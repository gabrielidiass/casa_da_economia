using UnityEngine;
using UnityEngine.UI;

namespace CasaDaEconomia
{
    [RequireComponent(typeof(Image))]
    public sealed class MiraInteracao : MonoBehaviour
    {
        private Image imagem;

        private void Awake()
        {
            imagem = GetComponent<Image>();
        }

        private void LateUpdate()
        {
            imagem.enabled = Cursor.lockState == CursorLockMode.Locked;
        }
    }
}
