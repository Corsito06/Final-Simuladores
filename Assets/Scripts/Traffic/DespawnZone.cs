using UnityEngine;
using SimuladorTrafico.Managers;

namespace SimuladorTrafico.Traffic
{
    [RequireComponent(typeof(Collider))]
    [RequireComponent(typeof(Rigidbody))]
    public class DespawnZone : MonoBehaviour
    {
        private void Reset()
        {
            ConfigurarComponentesTrigger();
        }

        private void Awake()
        {
            ConfigurarComponentesTrigger();
        }

        private void ConfigurarComponentesTrigger()
        {
            Collider col = GetComponent<Collider>();
            if (col != null && !col.isTrigger)
            {
                col.isTrigger = true;
            }

            Rigidbody rb = GetComponent<Rigidbody>();
            if (rb != null)
            {
                rb.isKinematic = true;
                rb.useGravity = false;
            }
        }

        private void OnTriggerEnter(Collider other)
        {
            Debug.Log("Tocó DespawnZone: " + other.name);

            CarAI car = other.GetComponentInParent<CarAI>();
            if (car == null) { Debug.Log("No encontró CarAI"); return; }

            if (!car.MarcarComoCompletado()) { Debug.Log("MarcarComoCompletado devolvió false"); return; }

            SimulationManager.Instance?.NotifyCarCompleted(car, car.TiempoDetenido);
            Destroy(car.gameObject);
        }
    }
}
