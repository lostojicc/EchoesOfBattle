using EchoesOfBattle.Client.Application.Run;
using EchoesOfBattle.Client.Infrastructure.Api;
using EchoesOfBattle.Client.Infrastructure.Configuration;
using UnityEngine;

namespace EchoesOfBattle.Client.Composition
{
    public sealed class ClientCompositionRoot : MonoBehaviour
    {
        [SerializeField] private ApiSettings apiSettings = null!;

        public static ClientCompositionRoot Instance { get; private set; } = null!;

        public IApiBaseUrlProvider ApiBaseUrlProvider { get; private set; } = null!;

        public IRunConfigurationApiClient RunConfigurationApiClient { get; private set; } = null!;

        public GameSession GameSession { get; private set; } = null!;

        public IStartRunUseCase StartRunUseCase { get; private set; } = null!;

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }

            if (apiSettings == null)
            {
                throw new MissingReferenceException("API settings asset is not assigned.");
            }

            Instance = this;
            DontDestroyOnLoad(gameObject);
            ApiBaseUrlProvider = new ScriptableObjectApiBaseUrlProvider(apiSettings);
            RunConfigurationApiClient = new RunConfigurationApiClient(ApiBaseUrlProvider);
            GameSession = new GameSession();
            StartRunUseCase = new StartRunUseCase(RunConfigurationApiClient, GameSession);
        }
    }
}
