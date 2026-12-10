using UnityEngine;
using SimuladorTrafico.Managers;

namespace SimuladorTrafico.Traffic
{
    public class CarSpawner : MonoBehaviour
    {
        [Header("Configuración de Avenida")]
        [SerializeField] private AvenidaEje avenida = AvenidaEje.Pellegrini;
        [SerializeField] private Transform spawnPoint;

        [Header("Prefabs de Vehículos")]
        [SerializeField] private GameObject[] vehiclePrefabs;

        [Header("Verificación de Espacio Libre")]
        [SerializeField] private LayerMask vehicleLayerMask = ~0;
        [SerializeField] private bool usarOverlapSphere = false;
        [SerializeField] private Vector3 overlapBoxHalfExtents = new Vector3(1.2f, 1.0f, 3.0f);
        [SerializeField] private float overlapSphereRadius = 3.0f;

        private float _temporizador;
        private readonly Collider[] _overlapBuffer = new Collider[4];

        private void Start()
        {
            // Arranca con un desfase aleatorio para que los spawners no disparen todos en el mismo frame
            _temporizador = Random.Range(0f, ObtenerIntervaloSpawn());
        }

        private void Update()
        {
            if (vehiclePrefabs == null || vehiclePrefabs.Length == 0) return;

            SimulationManager sim = SimulationManager.Instance;
            float tasaPorMinuto = sim != null ? sim.ObtenerTasaAvenida(avenida) : 15f;

            if (tasaPorMinuto <= 0f) return;

            float intervalo = 60f / tasaPorMinuto;
            _temporizador += Time.deltaTime;

            if (_temporizador >= intervalo)
            {
                if (PuntoSpawnLibre())
                {
                    InstanciarVehiculoAleatorio();
                    _temporizador = 0f;
                }
                else
                {
                    // Mantiene el temporizador listo para spawnear apenas se libere el túnel
                    _temporizador = intervalo;
                }
            }
        }

        private float ObtenerIntervaloSpawn()
        {
            SimulationManager sim = SimulationManager.Instance;
            float tasa = sim != null ? sim.ObtenerTasaAvenida(avenida) : 15f;
            return tasa > 0f ? 60f / tasa : 0f;
        }

        private bool PuntoSpawnLibre()
        {
            Transform punto = spawnPoint != null ? spawnPoint : transform;
            int hits;

            if (usarOverlapSphere)
            {
                hits = Physics.OverlapSphereNonAlloc(
                    punto.position,
                    overlapSphereRadius,
                    _overlapBuffer,
                    vehicleLayerMask,
                    QueryTriggerInteraction.Ignore);
            }
            else
            {
                hits = Physics.OverlapBoxNonAlloc(
                    punto.position,
                    overlapBoxHalfExtents,
                    _overlapBuffer,
                    punto.rotation,
                    vehicleLayerMask,
                    QueryTriggerInteraction.Ignore);
            }

            return hits == 0;
        }

        private void InstanciarVehiculoAleatorio()
        {
            Transform punto = spawnPoint != null ? spawnPoint : transform;
            int indice = Random.Range(0, vehiclePrefabs.Length);
            GameObject prefab = vehiclePrefabs[indice];

            if (prefab == null) return;

            Instantiate(prefab, punto.position, punto.rotation);
        }

        private void OnDrawGizmosSelected()
        {
            Transform punto = spawnPoint != null ? spawnPoint : transform;

            Gizmos.color = Color.green;
            if (usarOverlapSphere)
            {
                Gizmos.DrawWireSphere(punto.position, overlapSphereRadius);
            }
            else
            {
                Matrix4x4 previa = Gizmos.matrix;
                Gizmos.matrix = Matrix4x4.TRS(punto.position, punto.rotation, Vector3.one);
                Gizmos.DrawWireCube(Vector3.zero, overlapBoxHalfExtents * 2f);
                Gizmos.matrix = previa;
            }

            Gizmos.color = Color.yellow;
            Gizmos.DrawRay(punto.position, punto.forward * 4f);
        }
    }
}