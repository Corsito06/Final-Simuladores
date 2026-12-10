using TMPro;
using UnityEngine;
using UnityEngine.UI;
using SimuladorTrafico.Camera;
using SimuladorTrafico.Managers;

namespace SimuladorTrafico.UI
{
    public class UIManager : MonoBehaviour
    {
        [Header("Referencias de Escena")]
        [SerializeField] private CameraController cameraController;

        [Header("Sliders de Parámetros")]
        [SerializeField] private Slider sliderTasaPellegrini;
        [SerializeField] private Slider sliderTasaFrancia;
        [SerializeField] private Slider sliderVerdePellegrini;
        [SerializeField] private Slider sliderVerdeFrancia;
        [SerializeField] private Slider sliderVelocidadMaxima;
        [SerializeField] private Slider sliderDistanciaSeguridad;
        [SerializeField] private Slider sliderEscalaTiempo;

        [Header("Textos de Valores de Parámetros (TMP)")]
        [SerializeField] private TMP_Text txtTasaPellegrini;
        [SerializeField] private TMP_Text txtTasaFrancia;
        [SerializeField] private TMP_Text txtVerdePellegrini;
        [SerializeField] private TMP_Text txtVerdeFrancia;
        [SerializeField] private TMP_Text txtVelocidadMaxima;
        [SerializeField] private TMP_Text txtDistanciaSeguridad;
        [SerializeField] private TMP_Text txtEscalaTiempo;

        [Header("Textos de Métricas en Vivo (TMP)")]
        [SerializeField] private TMP_Text txtAutosDetenidos;
        [SerializeField] private TMP_Text txtTiempoEsperaPromedio;
        [SerializeField] private TMP_Text txtTotalCruzados;

        [Header("Botones de Control")]
        [SerializeField] private Button btnPlayPause;
        [SerializeField] private TMP_Text txtBtnPlayPause;
        [SerializeField] private Button btnReinicio;
        [SerializeField] private Button btnMute;
        [SerializeField] private TMP_Text txtBtnMute;

        [Header("Botones de Cámara")]
        [SerializeField] private Button btnCamara1;
        [SerializeField] private Button btnCamara2;
        [SerializeField] private Button btnCamara3;

        private void Start()
        {
            if (cameraController == null)
            {
                cameraController = FindObjectOfType<CameraController>();
            }

            InicializarSliders();
            ConectarBotones();
            SuscribirEventos();
            ActualizarTextosEstado();
            ActualizarMetricas();
        }

        private void OnDestroy()
        {
            if (SimulationManager.Instance != null)
            {
                SimulationManager.Instance.OnPauseStateChanged -= OnPauseStateChanged;
            }

            if (AudioManager.Instance != null)
            {
                AudioManager.Instance.OnMuteStateChanged -= OnMuteStateChanged;
            }
        }

        private void Update()
        {
            ActualizarMetricas();
        }

        private void InicializarSliders()
        {
            SimulationManager sim = SimulationManager.Instance;
            if (sim == null) return;

            ConfigurarSlider(sliderTasaPellegrini, sim.TasaPellegrini, v =>
            {
                SimulationManager.Instance?.SetTasaPellegrini(v);
                ActualizarTexto(txtTasaPellegrini, $"{v:0} autos/min");
            });
            ActualizarTexto(txtTasaPellegrini, $"{sim.TasaPellegrini:0} autos/min");

            ConfigurarSlider(sliderTasaFrancia, sim.TasaFrancia, v =>
            {
                SimulationManager.Instance?.SetTasaFrancia(v);
                ActualizarTexto(txtTasaFrancia, $"{v:0} autos/min");
            });
            ActualizarTexto(txtTasaFrancia, $"{sim.TasaFrancia:0} autos/min");

            ConfigurarSlider(sliderVerdePellegrini, sim.DuracionVerdePellegrini, v =>
            {
                SimulationManager.Instance?.SetDuracionVerdePellegrini(v);
                ActualizarTexto(txtVerdePellegrini, $"{v:0.0} s");
            });
            ActualizarTexto(txtVerdePellegrini, $"{sim.DuracionVerdePellegrini:0.0} s");

            ConfigurarSlider(sliderVerdeFrancia, sim.DuracionVerdeFrancia, v =>
            {
                SimulationManager.Instance?.SetDuracionVerdeFrancia(v);
                ActualizarTexto(txtVerdeFrancia, $"{v:0.0} s");
            });
            ActualizarTexto(txtVerdeFrancia, $"{sim.DuracionVerdeFrancia:0.0} s");

            ConfigurarSlider(sliderVelocidadMaxima, sim.VelocidadMaxima, v =>
            {
                SimulationManager.Instance?.SetVelocidadMaxima(v);
                ActualizarTexto(txtVelocidadMaxima, $"{v:0.0} m/s");
            });
            ActualizarTexto(txtVelocidadMaxima, $"{sim.VelocidadMaxima:0.0} m/s");

            ConfigurarSlider(sliderDistanciaSeguridad, sim.DistanciaSeguridad, v =>
            {
                SimulationManager.Instance?.SetDistanciaSeguridad(v);
                ActualizarTexto(txtDistanciaSeguridad, $"{v:0.0} m");
            });
            ActualizarTexto(txtDistanciaSeguridad, $"{sim.DistanciaSeguridad:0.0} m");

            ConfigurarSlider(sliderEscalaTiempo, sim.EscalaTiempo, v =>
            {
                SimulationManager.Instance?.SetTimeScale(v);
                ActualizarTexto(txtEscalaTiempo, $"{v:0.0}x");
            });
            ActualizarTexto(txtEscalaTiempo, $"{sim.EscalaTiempo:0.0}x");
        }

        private void ConfigurarSlider(Slider slider, float valorInicial, UnityEngine.Events.UnityAction<float> callback)
        {
            if (slider == null) return;

            slider.SetValueWithoutNotify(valorInicial);
            slider.onValueChanged.AddListener(callback);
        }

        private void ConectarBotones()
        {
            if (btnPlayPause != null)
            {
                btnPlayPause.onClick.AddListener(() =>
                {
                    AudioManager.Instance?.PlayUIClick();
                    SimulationManager.Instance?.TogglePause();
                });
            }

            if (btnReinicio != null)
            {
                btnReinicio.onClick.AddListener(() =>
                {
                    AudioManager.Instance?.PlayUIClick();
                    SimulationManager.Instance?.RestartSimulation();
                });
            }

            if (btnMute != null)
            {
                btnMute.onClick.AddListener(() =>
                {
                    AudioManager audio = AudioManager.Instance;
                    if (audio == null) return;

                    bool estabaSilenciado = audio.IsMuted;
                    if (!estabaSilenciado)
                    {
                        audio.PlayUIClick();
                    }

                    audio.ToggleMute();

                    if (estabaSilenciado)
                    {
                        audio.PlayUIClick();
                    }
                });
            }

            if (btnCamara1 != null)
            {
                btnCamara1.onClick.AddListener(() => cameraController?.SelectCamera(1));
            }

            if (btnCamara2 != null)
            {
                btnCamara2.onClick.AddListener(() => cameraController?.SelectCamera(2));
            }

            if (btnCamara3 != null)
            {
                btnCamara3.onClick.AddListener(() => cameraController?.SelectCamera(3));
            }
        }

        private void SuscribirEventos()
        {
            if (SimulationManager.Instance != null)
            {
                SimulationManager.Instance.OnPauseStateChanged += OnPauseStateChanged;
            }

            if (AudioManager.Instance != null)
            {
                AudioManager.Instance.OnMuteStateChanged += OnMuteStateChanged;
            }
        }

        private void OnPauseStateChanged(bool estaPausado)
        {
            ActualizarTexto(txtBtnPlayPause, estaPausado ? "Reanudar" : "Pausar");
        }

        private void OnMuteStateChanged(bool estaSilenciado)
        {
            ActualizarTexto(txtBtnMute, estaSilenciado ? "Activar Audio" : "Silenciar");
        }

        private void ActualizarTextosEstado()
        {
            if (SimulationManager.Instance != null)
            {
                OnPauseStateChanged(SimulationManager.Instance.IsPaused);
            }

            if (AudioManager.Instance != null)
            {
                OnMuteStateChanged(AudioManager.Instance.IsMuted);
            }
        }

        private void ActualizarMetricas()
        {
            SimulationManager sim = SimulationManager.Instance;
            if (sim == null) return;

            ActualizarTexto(txtAutosDetenidos, sim.AutosDetenidos.ToString());
            ActualizarTexto(txtTiempoEsperaPromedio, $"{sim.TiempoEsperaPromedio:0.00} s");
            ActualizarTexto(txtTotalCruzados, sim.TotalAutosCruzados.ToString());
        }

        private static void ActualizarTexto(TMP_Text campoTexto, string contenido)
        {
            if (campoTexto != null)
            {
                campoTexto.text = contenido;
            }
        }
    }
}
