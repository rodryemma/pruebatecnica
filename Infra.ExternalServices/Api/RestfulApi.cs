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
    public class RestfulApi : IRestfulApi
    {
        HttpClient _httpClient;
        ILogger<RestfulApi> _logger;

        public RestfulApi(HttpClient httpClient, ILogger<RestfulApi> logger)
        {
            _httpClient = httpClient;
            _logger = logger;
        }

        public async Task<IEnumerable<ObjectResponseDto>> GetAllAsync()
        {
            try
            {
                _logger.LogInformation("Iniciar para obtener todos los objects en servicio de api RestfulApi");
                var rse = await _httpClient.GetAsync("https://api.restful-api.dev/objects");
                rse.EnsureSuccessStatusCode();

                if (!rse.IsSuccessStatusCode)
                {
                    _logger.LogWarning($"Error: {rse.StatusCode} al querer obtener todos los objects en servicio de api RestfulApi");
                    return Enumerable.Empty<ObjectResponseDto>();
                }

                var json = await rse.Content.ReadAsStringAsync();

                _logger.LogInformation($"Deserealizando todos los objects en servicio de api RestfulApi");
                var objectsExternal = JsonSerializer.Deserialize<IEnumerable<ObjectExternalDto>>(json)!;
                var mapResponse = objectsExternal.Select(MapearObjectReponseDto).ToList();

                _logger.LogInformation($"Se obtuvo todos los objects en servicio de api RestfulApi");
                return mapResponse;
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error interno: {ex.Message} ");
                return Enumerable.Empty<ObjectResponseDto>();
            }
        }

        public async Task<ObjectResponseDto> GetIdAsync(string id)
        {
            try
            {
                _logger.LogInformation($"Iniciar para obtener objects id: {id} en servicio de api RestfulApi");
                var rse = await _httpClient.GetAsync($"https://api.restful-api.dev/objects/{id}");
                rse.EnsureSuccessStatusCode();

                if (!rse.IsSuccessStatusCode)
                {
                    _logger.LogWarning($"Error: {rse.StatusCode} al querer obtener el objects {id} en servicio de api RestfulApi");
                    return null;
                }

                var json = await rse.Content.ReadAsStringAsync();
                _logger.LogInformation($"Deserealizar objeto id: {id} en servicio de api RestfulApi");
                var objectExternal = JsonSerializer.Deserialize<ObjectExternalDto>(json)!;
                var mapResponse = MapearObjectReponseDto(objectExternal);
                _logger.LogInformation($"Se obtuvo el objects id: {id} en servicio de api RestfulApi");
                return mapResponse;
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error interno: {ex.Message} ");
                return null;
            }
        }

        public async Task<ObjectResponseDto> CreateAsync(ObjectCreateDto objectcreate)
        {
            try
            {
                _logger.LogInformation($"Iniciar mapeo para crear objects en servicio de api RestfulApi");
                var crearObjectExternal = MapearCreateExternalDto(objectcreate);

                _logger.LogInformation($"Iniciar serializar para crear objects en servicio de api RestfulApi");
                var jsonExternal = JsonSerializer.Serialize<ObjectExternalDto>(crearObjectExternal, new JsonSerializerOptions
                {
                    PropertyNamingPolicy = null,
                    DefaultIgnoreCondition = System.Text.Json.Serialization.JsonIgnoreCondition.WhenWritingNull,
                    WriteIndented = true
                });

                var httpExternal = new StringContent(jsonExternal, Encoding.UTF8, "application/json");

                _logger.LogInformation($"Iniciar para crear objects en servicio de api RestfulApi");
                var rse = await _httpClient.PostAsync("https://api.restful-api.dev/objects", httpExternal);
                if (!rse.IsSuccessStatusCode)
                {
                    _logger.LogWarning($"Error: {rse.StatusCode} al querer crear objects en servicio de api RestfulApi");

                    var errorExterno = await rse.Content.ReadAsStringAsync();
                    return null;
                }

                var rseJson = await rse.Content.ReadAsStringAsync();
                _logger.LogInformation($"Deserealizar objeto creado en servicio de api RestfulApi");

                var objectExternal = JsonSerializer.Deserialize<ObjectExternalDto>(rseJson)!;
                var mapResponse = MapearObjectReponseDto(objectExternal);
                //TODO : Agregar logger  
                return mapResponse;

            }
            catch (Exception ex)
            {
                _logger.LogError($"Error interno: {ex.Message} ");
                return null;
            }
        }
                
        public async Task<ObjectResponseDto> UpdateCompleteAsync(string id, ObjectCreateDto objectUpdate)
        {
            try
            {
                _logger.LogInformation($"Iniciar mapeo para actualizar completo objects en servicio de api RestfulApi");
                var updateObjectExternal = MapearCreateExternalDto(objectUpdate);

                _logger.LogInformation($"Iniciar serializar para actualizar completo objects en servicio de api RestfulApi");
                var jsonExternal = JsonSerializer.Serialize<ObjectExternalDto>(updateObjectExternal, new JsonSerializerOptions
                {
                    PropertyNamingPolicy = null,
                    DefaultIgnoreCondition = System.Text.Json.Serialization.JsonIgnoreCondition.WhenWritingNull,
                    WriteIndented = true
                });

                var httpExternal = new StringContent(jsonExternal, Encoding.UTF8, "application/json");

                _logger.LogInformation($"Iniciar para actualizar completo objects en servicio de api RestfulApi");
                var rse = await _httpClient.PutAsync($"https://api.restful-api.dev/objects/{id}", httpExternal);

                if (!rse.IsSuccessStatusCode)
                {
                    _logger.LogWarning($"Error: {rse.StatusCode} al querer actualizar completo objects en servicio de api RestfulApi");

                    return null;
                }


                var rseJson = await rse.Content.ReadAsStringAsync();

                _logger.LogInformation($"Deserealizar objeto actualizado completo en servicio de api RestfulApi");
                var objectExternal = JsonSerializer.Deserialize<ObjectExternalDto>(rseJson)!;
                var mapResponse = MapearObjectReponseDto(objectExternal);

                _logger.LogInformation($"Deserealizar objeto actualizado completo en servicio de api RestfulApi");
                return mapResponse;
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error interno: {ex.Message} ");
                return null;
            }
        }

        private ObjectResponseDto MapearObjectReponseDto(ObjectExternalDto objectExternalDto)
        {           
            return new ObjectResponseDto()
            {
                id = objectExternalDto.id,
                name = objectExternalDto.name,
                data = objectExternalDto.data
            };
        }

        private ObjectExternalDto MapearCreateExternalDto(ObjectCreateDto objectCreate)
        {
            return new ObjectExternalDto()
            {
                name = objectCreate.name,
                data = objectCreate.data
            };
        }


    }
}
