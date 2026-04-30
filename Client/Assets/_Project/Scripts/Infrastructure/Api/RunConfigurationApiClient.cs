using System;
using System.Threading;
using System.Threading.Tasks;
using EchoesOfBattle.Client.Infrastructure.Api.DTOs;
using UnityEngine;
using UnityEngine.Networking;

namespace EchoesOfBattle.Client.Infrastructure.Api
{
    public sealed class RunConfigurationApiClient : IRunConfigurationApiClient
    {
        private readonly IApiBaseUrlProvider _apiBaseUrlProvider;

        public RunConfigurationApiClient(IApiBaseUrlProvider apiBaseUrlProvider)
        {
            _apiBaseUrlProvider = apiBaseUrlProvider ?? throw new ArgumentNullException(nameof(apiBaseUrlProvider));
        }

        public async Task<RunConfigurationDto> GetRunConfiguration(CancellationToken cancellationToken = default)
        {
            var requestUrl = $"{_apiBaseUrlProvider.GetBaseUrl()}/api/run-configuration";

            using (var request = UnityWebRequest.Get(requestUrl))
            {
                var operation = request.SendWebRequest();

                while (!operation.isDone)
                {
                    cancellationToken.ThrowIfCancellationRequested();
                    await Task.Yield();
                }

                if (request.result != UnityWebRequest.Result.Success)
                {
                    throw new InvalidOperationException(
                        $"Failed to fetch run configuration. URL: {requestUrl}. Error: {request.error}");
                }

                var json = request.downloadHandler.text;
                var runConfiguration = JsonUtility.FromJson<RunConfigurationDto>(json);

                if (runConfiguration == null)
                {
                    throw new InvalidOperationException("Run configuration response could not be deserialized.");
                }

                return runConfiguration;
            }
        }
    }
}
