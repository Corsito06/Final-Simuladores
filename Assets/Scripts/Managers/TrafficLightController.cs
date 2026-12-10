using System;
using System.Collections.Generic;
using UnityEngine;

namespace SimuladorTrafico.Managers
{
    public enum EstadoLuz
    {
        Verde,
        Amarillo,
        Rojo
    }

    public enum FaseSemaforo
    {
        PellegriniVerde,
        PellegriniAmarillo,
        TodoRojoHaciaFrancia,
        FranciaVerde,
        FranciaAmarillo,
        TodoRojoHaciaPellegrini
    }

    public class TrafficLightController : MonoBehaviour
    {
        public static TrafficLightController Instance { get; private set; }

        [Serializable]
        public struct SemaforoVisual
        {
            public GameObject luzVerde;
            public GameObject luzAmarilla;
            public GameObject luzRoja;
        }

        [Header("Tiempos Fijos de Transición (segundos)")]
        [SerializeField] [Range(1f, 10f)] private float duracionAmarillo = 3f;
        [SerializeField] [Range(0.5f, 5f)] private float duracionTodoRojo = 1.5f;

        [Header("Semáforos Av. Pellegrini (Este-Oeste)")]
        [SerializeField] private SemaforoVisual[] semaforosPellegrini;
        [SerializeField] private GameObject[] stopZonesPellegrini;

        [Header("Semáforos Av. Francia (Norte-Sur)")]
        [SerializeField] private SemaforoVisual[] semaforosFrancia;
        [SerializeField] private GameObject[] stopZonesFrancia;

        public FaseSemaforo FaseActual { get; private set; } = FaseSemaforo.PellegriniVerde;
        public EstadoLuz EstadoPellegrini { get; private set; } = EstadoLuz.Verde;
        public EstadoLuz EstadoFrancia { get; private set; } = EstadoLuz.Rojo;

        private readonly Dictionary<Collider, AvenidaEje> _stopZoneMap = new Dictionary<Collider, AvenidaEje>();
        private float _temporizadorFase;

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }

            Instance = this;
            RegistrarStopZones(stopZonesPellegrini, AvenidaEje.Pellegrini);
            RegistrarStopZones(stopZonesFrancia, AvenidaEje.Francia);
        }

        private void Start()
        {
            CambiarFase(FaseSemaforo.PellegriniVerde);
        }

        private void OnDestroy()
        {
            if (Instance == this)
            {
                Instance = null;
            }
        }

        private void Update()
        {
            _temporizadorFase += Time.deltaTime;

            float duracionObjetivo = ObtenerDuracionFaseActual();
            if (_temporizadorFase >= duracionObjetivo)
            {
                AvanzarSiguienteFase();
            }
        }

        private float ObtenerDuracionFaseActual()
        {
            SimulationManager sim = SimulationManager.Instance;

            switch (FaseActual)
            {
                case FaseSemaforo.PellegriniVerde:
                    return sim != null ? sim.DuracionVerdePellegrini : 12f;

                case FaseSemaforo.FranciaVerde:
                    return sim != null ? sim.DuracionVerdeFrancia : 10f;

                case FaseSemaforo.PellegriniAmarillo:
                case FaseSemaforo.FranciaAmarillo:
                    return duracionAmarillo;

                case FaseSemaforo.TodoRojoHaciaFrancia:
                case FaseSemaforo.TodoRojoHaciaPellegrini:
                    return duracionTodoRojo;

                default:
                    return 1f;
            }
        }

        private void AvanzarSiguienteFase()
        {
            switch (FaseActual)
            {
                case FaseSemaforo.PellegriniVerde:
                    CambiarFase(FaseSemaforo.PellegriniAmarillo);
                    break;
                case FaseSemaforo.PellegriniAmarillo:
                    CambiarFase(FaseSemaforo.TodoRojoHaciaFrancia);
                    break;
                case FaseSemaforo.TodoRojoHaciaFrancia:
                    CambiarFase(FaseSemaforo.FranciaVerde);
                    break;
                case FaseSemaforo.FranciaVerde:
                    CambiarFase(FaseSemaforo.FranciaAmarillo);
                    break;
                case FaseSemaforo.FranciaAmarillo:
                    CambiarFase(FaseSemaforo.TodoRojoHaciaPellegrini);
                    break;
                case FaseSemaforo.TodoRojoHaciaPellegrini:
                    CambiarFase(FaseSemaforo.PellegriniVerde);
                    break;
            }
        }

        private void CambiarFase(FaseSemaforo nuevaFase)
        {
            FaseActual = nuevaFase;
            _temporizadorFase = 0f;

            switch (nuevaFase)
            {
                case FaseSemaforo.PellegriniVerde:
                    EstadoPellegrini = EstadoLuz.Verde;
                    EstadoFrancia = EstadoLuz.Rojo;
                    break;

                case FaseSemaforo.PellegriniAmarillo:
                    EstadoPellegrini = EstadoLuz.Amarillo;
                    EstadoFrancia = EstadoLuz.Rojo;
                    break;

                case FaseSemaforo.TodoRojoHaciaFrancia:
                case FaseSemaforo.TodoRojoHaciaPellegrini:
                    EstadoPellegrini = EstadoLuz.Rojo;
                    EstadoFrancia = EstadoLuz.Rojo;
                    break;

                case FaseSemaforo.FranciaVerde:
                    EstadoPellegrini = EstadoLuz.Rojo;
                    EstadoFrancia = EstadoLuz.Verde;
                    break;

                case FaseSemaforo.FranciaAmarillo:
                    EstadoPellegrini = EstadoLuz.Rojo;
                    EstadoFrancia = EstadoLuz.Amarillo;
                    break;
            }

            ActualizarLuces(semaforosPellegrini, EstadoPellegrini);
            ActualizarLuces(semaforosFrancia, EstadoFrancia);

            // En Verde la StopZone se desactiva; en Amarillo y Rojo permanece activa
            // para que CarAI pueda reducir velocidad (Amarillo) o frenar (Rojo).
            ActualizarStopZones(stopZonesPellegrini, EstadoPellegrini != EstadoLuz.Verde);
            ActualizarStopZones(stopZonesFrancia, EstadoFrancia != EstadoLuz.Verde);
        }

        private void RegistrarStopZones(GameObject[] stopZones, AvenidaEje avenida)
        {
            if (stopZones == null) return;

            for (int i = 0; i < stopZones.Length; i++)
            {
                GameObject zona = stopZones[i];
                if (zona == null) continue;

                Collider[] colliders = zona.GetComponentsInChildren<Collider>(true);
                for (int j = 0; j < colliders.Length; j++)
                {
                    if (colliders[j] != null)
                    {
                        _stopZoneMap[colliders[j]] = avenida;
                    }
                }
            }
        }

        private void ActualizarLuces(SemaforoVisual[] semaforos, EstadoLuz estado)
        {
            if (semaforos == null) return;

            for (int i = 0; i < semaforos.Length; i++)
            {
                SemaforoVisual s = semaforos[i];
                if (s.luzVerde != null) s.luzVerde.SetActive(estado == EstadoLuz.Verde);
                if (s.luzAmarilla != null) s.luzAmarilla.SetActive(estado == EstadoLuz.Amarillo);
                if (s.luzRoja != null) s.luzRoja.SetActive(estado == EstadoLuz.Rojo);
            }
        }

        private void ActualizarStopZones(GameObject[] stopZones, bool activa)
        {
            if (stopZones == null) return;

            for (int i = 0; i < stopZones.Length; i++)
            {
                if (stopZones[i] != null)
                {
                    stopZones[i].SetActive(activa);
                }
            }
        }

        /// <summary>
        /// Permite a CarAI saber si un Collider impactado corresponde a una StopZone
        /// y qué estado de luz (Amarillo o Rojo) tiene actualmente ese sentido.
        /// </summary>
        public bool TryGetStopZoneLight(Collider col, out EstadoLuz estado)
        {
            if (col != null && _stopZoneMap.TryGetValue(col, out AvenidaEje avenida))
            {
                estado = avenida == AvenidaEje.Pellegrini ? EstadoPellegrini : EstadoFrancia;
                return true;
            }

            estado = EstadoLuz.Verde;
            return false;
        }
    }
}
