using System;
using System.Globalization;
using System.IO;
using System.Text;
using UnityEngine;
using SimuladorTrafico.Managers;

namespace SimuladorTrafico.Logging
{
    public class DataLogger : MonoBehaviour
    {
        [Header("Configuración de Muestreo")]
        [SerializeField] private float intervaloMuestreoSegundos = 10f;
        [SerializeField] private string prefijoArchivo = "SimulacionTrafico";

        public string FilePath { get; private set; }

        private float _temporizadorMuestreo;
        private bool _archivoInicializado;

        private void Awake()
        {
            InicializarArchivoCSV();
        }

        private void Start()
        {
            if (SimulationManager.Instance != null)
            {
                SimulationManager.Instance.OnParameterChanged += RegistrarCambioParametro;
            }
        }

        private void OnDestroy()
        {
            if (SimulationManager.Instance != null)
            {
                SimulationManager.Instance.OnParameterChanged -= RegistrarCambioParametro;
            }
        }

        private void Update()
        {
            if (!_archivoInicializado) return;
            if (intervaloMuestreoSegundos <= 0f) return;

            _temporizadorMuestreo += Time.deltaTime;
            if (_temporizadorMuestreo >= intervaloMuestreoSegundos)
            {
                _temporizadorMuestreo -= intervaloMuestreoSegundos;
                EscribirFila("MuestreoPeriodico", "-", "-");
            }
        }

        private void InicializarArchivoCSV()
        {
            string nombreArchivo = $"{prefijoArchivo}_{DateTime.Now:yyyyMMdd_HHmmss}.csv";
            FilePath = Path.Combine(Application.persistentDataPath, nombreArchivo);

            try
            {
                string cabecera = "Timestamp,Evento,Parametro,Valor_Nuevo,Autos_En_Espera,Tiempo_Espera_Promedio,Total_Cruzados";
                File.WriteAllText(FilePath, cabecera + Environment.NewLine, Encoding.UTF8);
                _archivoInicializado = true;
                Debug.Log($"[DataLogger] Archivo CSV creado en: {FilePath}");
            }
            catch (Exception ex)
            {
                _archivoInicializado = false;
                Debug.LogError($"[DataLogger] Error al crear el archivo CSV: {ex.Message}");
            }
        }

        private void RegistrarCambioParametro(string nombreParametro, float valorNuevo)
        {
            string valorFormateado = valorNuevo.ToString("F2", CultureInfo.InvariantCulture);
            EscribirFila("CambioParametro", nombreParametro, valorFormateado);
        }

        private void EscribirFila(string evento, string parametro, string valorNuevo)
        {
            if (!_archivoInicializado) return;

            SimulationManager sim = SimulationManager.Instance;
            int autosEnEspera = sim != null ? sim.AutosDetenidos : 0;
            float tiempoEsperaPromedio = sim != null ? sim.TiempoEsperaPromedio : 0f;
            int totalCruzados = sim != null ? sim.TotalAutosCruzados : 0;

            string timestamp = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss", CultureInfo.InvariantCulture);
            string fila = string.Format(
                CultureInfo.InvariantCulture,
                "{0},{1},{2},{3},{4},{5:F2},{6}",
                timestamp,
                evento,
                parametro,
                valorNuevo,
                autosEnEspera,
                tiempoEsperaPromedio,
                totalCruzados);

            try
            {
                File.AppendAllText(FilePath, fila + Environment.NewLine, Encoding.UTF8);
            }
            catch (Exception ex)
            {
                Debug.LogError($"[DataLogger] Error al escribir en CSV: {ex.Message}");
            }
        }
    }
}
