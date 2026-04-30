using System;
using UnityEngine;

namespace EchoesOfBattle.Client.Infrastructure.Configuration
{
    [CreateAssetMenu(
        fileName = "ApiSettings",
        menuName = "Echoes Of Battle/Configuration/API Settings")]
    public sealed class ApiSettings : ScriptableObject
    {
        [Header("Environment")]
        [SerializeField] private ApiEnvironment environment = ApiEnvironment.Local;

        [Header("Base URLs")]
        [SerializeField] private string localBaseUrl = "http://localhost:5143";
        [SerializeField] private string renderBaseUrl = "https://echoesofbattle.onrender.com";

        [Header("Override")]
        [SerializeField] private bool useOverride;
        [SerializeField] private string overrideBaseUrl = string.Empty;

        public string GetBaseUrl()
        {
            var selectedBaseUrl = useOverride
                ? overrideBaseUrl
                : environment switch
                {
                    ApiEnvironment.Local => localBaseUrl,
                    ApiEnvironment.Render => renderBaseUrl,
                    _ => throw new ArgumentOutOfRangeException()
                };

            if (string.IsNullOrWhiteSpace(selectedBaseUrl))
            {
                throw new InvalidOperationException("API base URL must be configured.");
            }

            return selectedBaseUrl.Trim().TrimEnd('/');
        }
    }
}
