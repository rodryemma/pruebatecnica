using Application.DTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using Microsoft.Extensions.Logging;
using Application.Interfaces.External;


namespace Infra.ExternalServices.Api
{
    public class WebHook : IWebHook
    {
        HttpClient _httpClient;
        ILogger<WebHook> _logger;


        public WebHook(HttpClient httpClient, ILogger<WebHook> logger)
        {
            _httpClient = httpClient;
            _logger = logger;
        }

        public async Task<int> CrearUser(UserRandomCreateDto userRandomCreate, string header, string valor, string id)
        {
            try
            {
                _logger.LogInformation($"Serializar UserRamdon en service a Api WebHook");
                var jsonExternal = JsonSerializer.Serialize<UserRandomCreateDto>(userRandomCreate);

                var httpExternal = new StringContent(jsonExternal, Encoding.UTF8, "application/json");

                _httpClient.DefaultRequestHeaders.Add(header, valor);

                _logger.LogInformation($"Iniciar Post id: {id} en service a Api WebHook");
                var rse = await _httpClient.PostAsync($"https://webhook.link/{id}", httpExternal);
                if (!rse.IsSuccessStatusCode)
                {
                    _logger.LogWarning($"Error al crear usuario id: {id} en Api WebHook");
                    var errorExterno = await rse.Content.ReadAsStringAsync();
                    return (int)rse.StatusCode;
                }

                _logger.LogInformation($"Se creo usuario id: {id} en Api WebHook");
                return (int)rse.StatusCode;

            }
            catch (Exception ex)
            {
                _logger.LogError($"Error en servicio : {ex.Message}");
                return 400;
            }
        }

        
    }
}
