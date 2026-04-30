using EchoesOfBattle.Client.Composition;
using UnityEngine;

namespace EchoesOfBattle.Client.Presentation.Shared
{
    public sealed class ApiBaseUrlProbe : MonoBehaviour
    {
        private void Start()
        {
            if (ClientCompositionRoot.Instance == null)
            {
                Debug.LogError("ClientCompositionRoot instance is not available.");
                return;
            }

            var baseUrl = ClientCompositionRoot.Instance.ApiBaseUrlProvider.GetBaseUrl();
            Debug.Log($"Configured API base URL: {baseUrl}");
        }
    }
}
