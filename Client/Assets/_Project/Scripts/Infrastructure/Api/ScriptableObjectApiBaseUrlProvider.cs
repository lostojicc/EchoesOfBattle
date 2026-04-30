using System;
using EchoesOfBattle.Client.Infrastructure.Configuration;

namespace EchoesOfBattle.Client.Infrastructure.Api
{
    public sealed class ScriptableObjectApiBaseUrlProvider : IApiBaseUrlProvider
    {
        private readonly ApiSettings _apiSettings;

        public ScriptableObjectApiBaseUrlProvider(ApiSettings apiSettings)
        {
            _apiSettings = apiSettings ?? throw new ArgumentNullException(nameof(apiSettings));
        }

        public string GetBaseUrl()
        {
            return _apiSettings.GetBaseUrl();
        }
    }
}
