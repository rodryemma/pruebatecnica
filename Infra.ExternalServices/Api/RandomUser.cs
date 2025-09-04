using Application.DTOs;
using Application.Interfaces.External;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace Infra.ExternalServices.Api
{
    public class RandomUser : IRandomUser
    {
        HttpClient _httpClient;
        ILogger<RandomUser> _logger;

        public RandomUser(HttpClient httpClient, ILogger<RandomUser> logger)
        {
            _httpClient = httpClient;
            _logger = logger;
        }

        public async Task<UserRandomResponseDto> GetUserRandom()
        {
            try
            {
                _logger.LogInformation("Iniciar para obtener User Ramdon en servicio de api RandomUser");

                var rse = await _httpClient.GetAsync("https://randomuser.me/api");
                rse.EnsureSuccessStatusCode();

                if (!rse.IsSuccessStatusCode)
                {
                    _logger.LogWarning($"Error: {rse.StatusCode} al querer obtener User Ramdon en servicio de api RandomUser");

                    return null;
                }

                var json = await rse.Content.ReadAsStringAsync();
                _logger.LogInformation($"Deserealizando User Ramdon en servicio de api RandomUser");

                var userExternal = JsonSerializer.Deserialize<UserRandomResponseDto>(json)!;

                _logger.LogInformation($"Se obtuvo User Ramdon en servicio de api RandomUser");

                return userExternal;
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error interno: {ex.Message} ");
                return null;
            }
        }
    }
}
