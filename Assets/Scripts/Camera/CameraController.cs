using UnityEngine;
using SimuladorTrafico.Managers;
using UnityCamera = UnityEngine.Camera;

namespace SimuladorTrafico.Camera
{
    public class CameraController : MonoBehaviour
    {
        [Header("Cámara Principal")]
        [SerializeField] private UnityCamera mainCamera;

        [Header("Posiciones Predefinidas")]
        [SerializeField] private Transform camPosGeneral;
        [SerializeField] private Transform camPosEsquinaNorte;
        [SerializeField] private Transform camPosEsquinaSur;

        [Header("Transición Suave")]
        [SerializeField] [Range(1f, 20f)] private float velocidadTransicion = 6f;
        [SerializeField] private bool posicionarAlInicio = true;

        private Transform _objetivoActual;
        private int _indiceActual = 1;

        private void Awake()
        {
            if (mainCamera == null)
            {
                mainCamera = UnityCamera.main;
            }
        }

        private void Start()
        {
            _objetivoActual = ObtenerTransformPorIndice(1);

            if (posicionarAlInicio && mainCamera != null && _objetivoActual != null)
            {
                mainCamera.transform.position = _objetivoActual.position;
                mainCamera.transform.rotation = _objetivoActual.rotation;
            }
        }

        private void Update()
        {
            if (Input.GetKeyDown(KeyCode.Alpha1) || Input.GetKeyDown(KeyCode.Keypad1))
            {
                SelectCamera(1);
            }
            else if (Input.GetKeyDown(KeyCode.Alpha2) || Input.GetKeyDown(KeyCode.Keypad2))
            {
                SelectCamera(2);
            }
            else if (Input.GetKeyDown(KeyCode.Alpha3) || Input.GetKeyDown(KeyCode.Keypad3))
            {
                SelectCamera(3);
            }

            MoverSuavemente();
        }

        /// <summary>
        /// Selecciona una de las 3 cámaras (1: General, 2: Esquina Norte, 3: Esquina Sur).
        /// </summary>
        public void SelectCamera(int indice)
        {
            Transform destino = ObtenerTransformPorIndice(indice);
            if (destino == null) return;

            _indiceActual = indice;
            _objetivoActual = destino;
            AudioManager.Instance?.PlayUIClick();
        }

        public void SelectCameraGeneral() => SelectCamera(1);
        public void SelectCameraEsquinaNorte() => SelectCamera(2);
        public void SelectCameraEsquinaSur() => SelectCamera(3);

        public int IndiceActual => _indiceActual;

        private Transform ObtenerTransformPorIndice(int indice)
        {
            switch (indice)
            {
                case 1: return camPosGeneral;
                case 2: return camPosEsquinaNorte;
                case 3: return camPosEsquinaSur;
                default: return camPosGeneral;
            }
        }

        private void MoverSuavemente()
        {
            if (mainCamera == null || _objetivoActual == null) return;

            float t = 1f - Mathf.Exp(-velocidadTransicion * Time.unscaledDeltaTime);
            mainCamera.transform.position = Vector3.Lerp(mainCamera.transform.position, _objetivoActual.position, t);
            mainCamera.transform.rotation = Quaternion.Slerp(mainCamera.transform.rotation, _objetivoActual.rotation, t);
        }
    }
}
