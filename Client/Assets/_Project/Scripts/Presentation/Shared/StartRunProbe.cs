using System;
using EchoesOfBattle.Client.Composition;
using UnityEngine;

namespace EchoesOfBattle.Client.Presentation.Shared
{
    public sealed class StartRunProbe : MonoBehaviour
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

                var runState = await ClientCompositionRoot.Instance.StartRunUseCase.Execute();

                Debug.Log(
                    $"Run initialized successfully. " +
                    $"Player: {runState.Configuration.playerCharacter.name}, " +
                    $"Level: {runState.PlayerProgress.CurrentLevel}, " +
                    $"Selected encounter: {runState.SelectedEncounterId}, " +
                    $"Learned abilities: {runState.PlayerProgress.LearnedAbilities.Count}");
            }
            catch (Exception exception)
            {
                Debug.LogError($"Failed to initialize run: {exception}");
            }
        }
    }
}
