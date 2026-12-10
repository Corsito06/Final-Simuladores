using System;
using UnityEngine;

namespace SimuladorTrafico.Managers
{
    public class AudioManager : MonoBehaviour
    {
        public static AudioManager Instance { get; private set; }

        [Header("Audio Sources")]
        [SerializeField] private AudioSource ambientSource;
        [SerializeField] private AudioSource sfxSource;

        [Header("Clips de Audio")]
        [SerializeField] private AudioClip ambientClip;
        [SerializeField] private AudioClip uiClickClip;

        [Header("Estado Inicial")]
        [SerializeField] private bool iniciarSilenciado = false;

        public bool IsMuted { get; private set; }

        public event Action<bool> OnMuteStateChanged;

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }

            Instance = this;
            IsMuted = iniciarSilenciado;
            AplicarMute();
        }

        private void Start()
        {
            IniciarAmbiente();
        }

        private void OnDestroy()
        {
            if (Instance == this)
            {
                AudioListener.volume = 1f;
                Instance = null;
            }
        }

        private void IniciarAmbiente()
        {
            if (ambientSource == null || ambientClip == null) return;

            ambientSource.clip = ambientClip;
            ambientSource.loop = true;
            if (!ambientSource.isPlaying)
            {
                ambientSource.Play();
            }
        }

        public void PlayUIClick()
        {
            if (IsMuted) return;
            if (sfxSource == null || uiClickClip == null) return;

            sfxSource.PlayOneShot(uiClickClip);
        }

        public void ToggleMute()
        {
            IsMuted = !IsMuted;
            AplicarMute();
            OnMuteStateChanged?.Invoke(IsMuted);
        }

        public void SetMute(bool muted)
        {
            if (IsMuted == muted) return;
            IsMuted = muted;
            AplicarMute();
            OnMuteStateChanged?.Invoke(IsMuted);
        }

        private void AplicarMute()
        {
            AudioListener.volume = IsMuted ? 0f : 1f;

            if (ambientSource != null)
            {
                ambientSource.mute = IsMuted;
            }

            if (sfxSource != null)
            {
                sfxSource.mute = IsMuted;
            }
        }
    }
}
