using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using SimuladorTrafico.Traffic;

namespace SimuladorTrafico.Managers
{
    public enum AvenidaEje
    {
        Pellegrini,
        Francia
    }

    public class SimulationManager : MonoBehaviour
    {
        public static SimulationManager Instance { get; private set; }

        [Header("Control de Tiempo")]
        [SerializeField] [Range(0.1f, 5f)] private float escalaTiempo = 1f;
        [SerializeField] private bool iniciarPausado = false;

        [Header("Tasas de Llegada (autos/min)")]
        [SerializeField] [Range(0f, 120f)] private float tasaPellegrini = 20f;
        [SerializeField] [Range(0f, 120f)] private float tasaFrancia = 15f;

        [Header("Duración de Luz Verde (segundos)")]
        [SerializeField] [Range(3f, 60f)] private float duracionVerdePellegrini = 12f;
        [SerializeField] [Range(3f, 60f)] private float duracionVerdeFrancia = 10f;

        [Header("Comportamiento Vehicular")]
        [SerializeField] [Range(2f, 40f)] private float velocidadMaxima = 12f;
        [SerializeField] [Range(1f, 20f)] private float distanciaSeguridad = 5f;

        public bool IsPaused { get; private set; }
        public float EscalaTiempo => escalaTiempo;

        public float TasaPellegrini => tasaPellegrini;
        public float TasaFrancia => tasaFrancia;
        public float DuracionVerdePellegrini => duracionVerdePellegrini;
        public float DuracionVerdeFrancia => duracionVerdeFrancia;
        public float VelocidadMaxima => velocidadMaxima;
        public float DistanciaSeguridad => distanciaSeguridad;

        // Métricas en vivo
        public int AutosDetenidos => _autosDetenidos.Count;
        public int TotalAutosCruzados { get; private set; }
        public float TiempoEsperaPromedio => TotalAutosCruzados > 0
            ? _tiempoEsperaAcumulado / TotalAutosCruzados
            : 0f;

        public event Action<string, float> OnParameterChanged;
        public event Action<bool> OnPauseStateChanged;

        private readonly HashSet<CarAI> _autosDetenidos = new HashSet<CarAI>();
        private float _tiempoEsperaAcumulado;

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }

            Instance = this;
            escalaTiempo = Mathf.Clamp(escalaTiempo, 0.1f, 10f);
            IsPaused = iniciarPausado;
            AplicarEscalaTiempo();
        }

        private void OnDestroy()
        {
            if (Instance == this)
            {
                Instance = null;
            }
        }

        // --- Control de Simulación ---

        public void Play()
        {
            if (!IsPaused) return;
            IsPaused = false;
            AplicarEscalaTiempo();
            OnPauseStateChanged?.Invoke(IsPaused);
        }

        public void Pause()
        {
            if (IsPaused) return;
            IsPaused = true;
            AplicarEscalaTiempo();
            OnPauseStateChanged?.Invoke(IsPaused);
        }

        public void TogglePause()
        {
            IsPaused = !IsPaused;
            AplicarEscalaTiempo();
            OnPauseStateChanged?.Invoke(IsPaused);
        }

        public void SetTimeScale(float nuevaEscala, bool notificarLog = true)
        {
            float valor = Mathf.Clamp(nuevaEscala, 0.1f, 10f);
            if (Mathf.Approximately(escalaTiempo, valor)) return;

            escalaTiempo = valor;
            AplicarEscalaTiempo();

            if (notificarLog)
            {
                OnParameterChanged?.Invoke("EscalaTiempo", escalaTiempo);
            }
        }

        public void RestartSimulation()
        {
            Time.timeScale = 1f;
            Scene escenaActual = SceneManager.GetActiveScene();
            SceneManager.LoadScene(escenaActual.buildIndex);
        }

        private void AplicarEscalaTiempo()
        {
            Time.timeScale = IsPaused ? 0f : escalaTiempo;
        }

        // --- Setters de Parámetros en Tiempo Real ---

        public void SetTasaPellegrini(float valor, bool notificarLog = true)
        {
            float clamped = Mathf.Max(0f, valor);
            if (Mathf.Approximately(tasaPellegrini, clamped)) return;

            tasaPellegrini = clamped;
            if (notificarLog)
            {
                OnParameterChanged?.Invoke("TasaPellegrini", tasaPellegrini);
            }
        }

        public void SetTasaFrancia(float valor, bool notificarLog = true)
        {
            float clamped = Mathf.Max(0f, valor);
            if (Mathf.Approximately(tasaFrancia, clamped)) return;

            tasaFrancia = clamped;
            if (notificarLog)
            {
                OnParameterChanged?.Invoke("TasaFrancia", tasaFrancia);
            }
        }

        public void SetDuracionVerdePellegrini(float valor, bool notificarLog = true)
        {
            float clamped = Mathf.Max(1f, valor);
            if (Mathf.Approximately(duracionVerdePellegrini, clamped)) return;

            duracionVerdePellegrini = clamped;
            if (notificarLog)
            {
                OnParameterChanged?.Invoke("DuracionVerdePellegrini", duracionVerdePellegrini);
            }
        }

        public void SetDuracionVerdeFrancia(float valor, bool notificarLog = true)
        {
            float clamped = Mathf.Max(1f, valor);
            if (Mathf.Approximately(duracionVerdeFrancia, clamped)) return;

            duracionVerdeFrancia = clamped;
            if (notificarLog)
            {
                OnParameterChanged?.Invoke("DuracionVerdeFrancia", duracionVerdeFrancia);
            }
        }

        public void SetVelocidadMaxima(float valor, bool notificarLog = true)
        {
            float clamped = Mathf.Max(0.5f, valor);
            if (Mathf.Approximately(velocidadMaxima, clamped)) return;

            velocidadMaxima = clamped;
            if (notificarLog)
            {
                OnParameterChanged?.Invoke("VelocidadMaxima", velocidadMaxima);
            }
        }

        public void SetDistanciaSeguridad(float valor, bool notificarLog = true)
        {
            float clamped = Mathf.Max(0.5f, valor);
            if (Mathf.Approximately(distanciaSeguridad, clamped)) return;

            distanciaSeguridad = clamped;
            if (notificarLog)
            {
                OnParameterChanged?.Invoke("DistanciaSeguridad", distanciaSeguridad);
            }
        }

        public float ObtenerTasaAvenida(AvenidaEje avenida)
        {
            return avenida == AvenidaEje.Pellegrini ? tasaPellegrini : tasaFrancia;
        }

        // --- Registro de Métricas ---

        public void SetCarStoppedState(CarAI car, bool estaDetenido)
        {
            if (car == null) return;

            if (estaDetenido)
            {
                _autosDetenidos.Add(car);
            }
            else
            {
                _autosDetenidos.Remove(car);
            }
        }

        public void UnregisterCar(CarAI car)
        {
            if (car == null) return;
            _autosDetenidos.Remove(car);
        }

        public void NotifyCarCompleted(CarAI car, float tiempoDetenido)
        {
            if (car != null)
            {
                _autosDetenidos.Remove(car);
            }

            TotalAutosCruzados++;
            _tiempoEsperaAcumulado += Mathf.Max(0f, tiempoDetenido);
        }
    }
}
