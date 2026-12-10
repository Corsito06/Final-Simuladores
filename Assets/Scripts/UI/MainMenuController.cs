using UnityEngine;
using SimuladorTrafico.Managers;

namespace SimuladorTrafico.UI
{
    public class MainMenuController : MonoBehaviour
    {
        [Header("Paneles del Menú")]
        [SerializeField] private GameObject panelMenuInicio;
        [SerializeField] private GameObject panelTutorial;
        [SerializeField] private GameObject panelCreditos;

        [Header("HUD de la Simulación")]
        [SerializeField] private GameObject[] hudSimulacion;

        private void Start()
        {
            if (panelMenuInicio != null) panelMenuInicio.SetActive(true);
            if (panelTutorial != null) panelTutorial.SetActive(false);
            if (panelCreditos != null) panelCreditos.SetActive(false);

            ConfigurarHud(false);
            Time.timeScale = 0f;
        }

        public void Jugar()
        {
            AudioManager.Instance?.PlayUIClick();

            if (panelMenuInicio != null) panelMenuInicio.SetActive(false);
            if (panelTutorial != null) panelTutorial.SetActive(false);
            if (panelCreditos != null) panelCreditos.SetActive(false);

            ConfigurarHud(true);
            Time.timeScale = 1f;
        }

        public void AbrirTutorial()
        {
            AudioManager.Instance?.PlayUIClick();

            if (panelMenuInicio != null) panelMenuInicio.SetActive(false);
            if (panelTutorial != null) panelTutorial.SetActive(true);
        }

        public void AbrirCreditos()
        {
            AudioManager.Instance?.PlayUIClick();

            if (panelMenuInicio != null) panelMenuInicio.SetActive(false);
            if (panelCreditos != null) panelCreditos.SetActive(true);
        }

        public void VolverAlMenu()
        {
            AudioManager.Instance?.PlayUIClick();

            if (panelTutorial != null) panelTutorial.SetActive(false);
            if (panelCreditos != null) panelCreditos.SetActive(false);
            if (panelMenuInicio != null) panelMenuInicio.SetActive(true);
        }

        private void ConfigurarHud(bool activo)
        {
            if (hudSimulacion == null) return;

            for (int i = 0; i < hudSimulacion.Length; i++)
            {
                if (hudSimulacion[i] != null)
                {
                    hudSimulacion[i].SetActive(activo);
                }
            }
        }
    }
}
