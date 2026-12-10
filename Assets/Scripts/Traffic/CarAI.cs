using UnityEngine;
using SimuladorTrafico.Managers;

namespace SimuladorTrafico.Traffic
{
    public class CarAI : MonoBehaviour
    {
        [Header("Detección (Raycast)")]
        [SerializeField] private float raycastForwardOffset = 1.2f;
        [SerializeField] private float raycastHeight = 0.6f;
        [SerializeField] private LayerMask detectionLayerMask = ~0;

        [Header("Aceleración y Frenado")]
        [SerializeField] private float aceleracion = 6f;
        [SerializeField] private float frenadoSuave = 8f;
        [SerializeField] [Range(0.1f, 0.9f)] private float factorVelocidadAmarillo = 0.45f;
        [SerializeField] private float margenDetencion = 0.4f;

        public float VelocidadActual { get; private set; }
        public float TiempoDetenido { get; private set; }
        public bool EstaDetenido { get; private set; }

        private readonly RaycastHit[] _hitBuffer = new RaycastHit[8];
        private bool _completado;

        private void Start()
        {
            SimulationManager.Instance?.SetCarStoppedState(this, true);
            EstaDetenido = true;
        }

        private void OnDestroy()
        {
            SimulationManager.Instance?.UnregisterCar(this);
        }

        private void Update()
        {
            if (Time.deltaTime <= 0f) return;

            SimulationManager sim = SimulationManager.Instance;
            float velocidadMax = sim != null ? sim.VelocidadMaxima : 12f;
            float distanciaSeguridad = sim != null ? sim.DistanciaSeguridad : 5f;

            EvaluarEntorno(velocidadMax, distanciaSeguridad, out float velocidadObjetivo, out float distanciaObstaculo);
            ActualizarVelocidadYMovimiento(velocidadObjetivo, distanciaObstaculo);
            ActualizarRegistroDetencion();
        }

        private void EvaluarEntorno(
            float velocidadMax,
            float distanciaSeguridad,
            out float velocidadObjetivo,
            out float distanciaObstaculo)
        {
            velocidadObjetivo = velocidadMax;
            distanciaObstaculo = float.MaxValue;

            Vector3 origen = transform.position
                + transform.up * raycastHeight
                + transform.forward * raycastForwardOffset;

            int hitCount = Physics.RaycastNonAlloc(
                origen,
                transform.forward,
                _hitBuffer,
                distanciaSeguridad,
                detectionLayerMask,
                QueryTriggerInteraction.Collide);

            TrafficLightController semaforos = TrafficLightController.Instance;

            for (int i = 0; i < hitCount; i++)
            {
                RaycastHit hit = _hitBuffer[i];
                if (hit.collider == null) continue;

                // Ignorar colliders propios del mismo vehículo
                if (hit.collider.transform.root == transform.root) continue;

                if (semaforos != null && semaforos.TryGetStopZoneLight(hit.collider, out EstadoLuz luz))
                {
                    if (luz == EstadoLuz.Rojo)
                    {
                        velocidadObjetivo = 0f;
                        if (hit.distance < distanciaObstaculo)
                        {
                            distanciaObstaculo = hit.distance;
                        }
                    }
                    else if (luz == EstadoLuz.Amarillo)
                    {
                        float velocidadAmarillo = velocidadMax * factorVelocidadAmarillo;
                        if (velocidadAmarillo < velocidadObjetivo)
                        {
                            velocidadObjetivo = velocidadAmarillo;
                        }
                    }
                }
                else
                {
                    // Otro vehículo u obstáculo sólido adelante
                    velocidadObjetivo = 0f;
                    if (hit.distance < distanciaObstaculo)
                    {
                        distanciaObstaculo = hit.distance;
                    }
                }
            }
        }

        private void ActualizarVelocidadYMovimiento(float velocidadObjetivo, float distanciaObstaculo)
        {
            if (velocidadObjetivo > VelocidadActual)
            {
                VelocidadActual = Mathf.MoveTowards(VelocidadActual, velocidadObjetivo, aceleracion * Time.deltaTime);
            }
            else if (velocidadObjetivo < VelocidadActual)
            {
                float tasaFrenado = frenadoSuave;

                // Ajusta el frenado si el obstáculo requiere detenerse antes de superarlo
                if (velocidadObjetivo <= 0.01f && distanciaObstaculo < float.MaxValue)
                {
                    if (distanciaObstaculo <= margenDetencion)
                    {
                        VelocidadActual = 0f;
                        return;
                    }

                    float distanciaDisponible = Mathf.Max(0.15f, distanciaObstaculo - margenDetencion);
                    float frenadoRequerido = (VelocidadActual * VelocidadActual) / (2f * distanciaDisponible);
                    tasaFrenado = Mathf.Max(frenadoSuave, frenadoRequerido);
                }

                VelocidadActual = Mathf.MoveTowards(VelocidadActual, velocidadObjetivo, tasaFrenado * Time.deltaTime);
            }

            transform.Translate(Vector3.forward * (VelocidadActual * Time.deltaTime), Space.Self);
        }

        private void ActualizarRegistroDetencion()
        {
            bool detenidoAhora = VelocidadActual < 0.1f;

            if (detenidoAhora)
            {
                TiempoDetenido += Time.deltaTime;
            }

            if (detenidoAhora != EstaDetenido)
            {
                EstaDetenido = detenidoAhora;
                SimulationManager.Instance?.SetCarStoppedState(this, EstaDetenido);
            }
        }

        public bool MarcarComoCompletado()
        {
            if (_completado) return false;
            _completado = true;
            return true;
        }

        private void OnDrawGizmosSelected()
        {
            float distancia = Application.isPlaying && SimulationManager.Instance != null
                ? SimulationManager.Instance.DistanciaSeguridad
                : 5f;

            Vector3 origen = transform.position
                + transform.up * raycastHeight
                + transform.forward * raycastForwardOffset;

            Gizmos.color = Color.cyan;
            Gizmos.DrawWireSphere(origen, 0.12f);
            Gizmos.DrawRay(origen, transform.forward * distancia);
        }
    }
}
