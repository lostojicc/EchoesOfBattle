using System;
using EchoesOfBattle.Client.Composition;
using EchoesOfBattle.Client.Infrastructure.Api;
using UnityEngine;

namespace EchoesOfBattle.Client.Presentation.Shared
{
    public sealed class RunConfigurationFetchProbe : MonoBehaviour
    {
        private async void Start()
        {
            try
            {
                if (ClientCompositionRoot.Instance == null)
                {
                    Debug.LogError("ClientCompositionRoot instance is not available.");
                    return;
                }

                var apiClient = new RunConfigurationApiClient(
                    ClientCompositionRoot.Instance.ApiBaseUrlProvider);

                var runConfiguration = await apiClient.GetRunConfiguration();

                Debug.Log(
                    $"Run configuration fetched successfully. " +
                    $"Player: {runConfiguration.playerCharacter.name}, " +
                    $"Encounters: {runConfiguration.encounters.Count}, " +
                    $"Starting encounter: {runConfiguration.startingEncounterId}");
            }
            catch (Exception exception)
            {
                Debug.LogError($"Failed to fetch run configuration: {exception}");
            }
        }
    }
}
