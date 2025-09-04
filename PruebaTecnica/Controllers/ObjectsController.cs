using Application.DTOs;
using Application.Interfaces;
using Application.Interfaces.External;
using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using System.Text.Json;

namespace PruebaTecnica.Controllers
{
    [ApiController]
    [Route("objects")]
    [Produces("application/json")]
    public class ObjectsController : ControllerBase
    {
        IRestfulApiService _restfulApi;
        ILogger<ObjectsController> _logger;


        public ObjectsController(IRestfulApiService restfulApi, ILogger<ObjectsController> logger)
        {
            _restfulApi = restfulApi;
            _logger = logger;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<ObjectResponseDto>>> GetAll()
        {
            try
            {
                _logger.LogInformation("Iniciar GetAll objects a Api RestFulApi");
                var rse = await _restfulApi.GetAllAsyncService();
                if (rse == null || !rse.Any())
                {
                    _logger.LogWarning("No se encontraron objects en Api RestFulApi");
                    return Ok(new List<ObjectResponseDto>());
                }

                _logger.LogInformation("Se inicia serializacion de Objects");
                var ojectsExternal = JsonSerializer.Serialize<IEnumerable<ObjectResponseDto>>(rse, new JsonSerializerOptions
                {
                    PropertyNamingPolicy = null,
                    DefaultIgnoreCondition = System.Text.Json.Serialization.JsonIgnoreCondition.WhenWritingNull,
                    WriteIndented = true
                });

                _logger.LogInformation("Se obtuvo objects en Api RestFulApi");
                return Content(ojectsExternal);
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error interno: {ex.Message} ");
                return BadRequest(ex.Message);
            }
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<ObjectResponseDto>> GetId(string id)
        {
            try
            {
                _logger.LogInformation($"Iniciar GetId object: {id} a Api RestFulApi");
                var rse = await _restfulApi.GetIdAsyncService(id);
                if (rse == null)
                {
                    _logger.LogWarning($"No se encontro object: {id} en Api RestFulApi");
                    return Ok(new List<ObjectResponseDto>());
                }

                _logger.LogInformation($"Se inicia serializacion de Object: {id}");
                var ojectsExternal = JsonSerializer.Serialize<ObjectResponseDto>(rse, new JsonSerializerOptions
                {
                    PropertyNamingPolicy = null,
                    DefaultIgnoreCondition = System.Text.Json.Serialization.JsonIgnoreCondition.WhenWritingNull,
                    WriteIndented = true
                });

                _logger.LogInformation($"Se obtuvo object: {id} en Api RestFulApi");
                return Content(ojectsExternal);
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error interno: {ex.Message} ");
                return BadRequest(ex.Message);
            }
        }

        [HttpPost]
        public async Task<ActionResult> CrearObject([FromBody] ObjectCreateDto objectCreate)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    _logger.LogWarning($"Se envio un object vacio");
                    return BadRequest(ModelState);
                }

                _logger.LogInformation($"Iniciar CrearObject a Api RestFulApi");
                var rse = await _restfulApi.CreateAsyncService(objectCreate);

                if (rse == null)
                {
                    _logger.LogWarning($"No se pudo crear nuevo object en api externa");
                    return BadRequest("No se pudo crear nuevo object en api externa");
                }

                _logger.LogInformation($"Se creo object: {rse.id} en Api RestFulApi");
                return CreatedAtAction(nameof(GetId), new { id = rse.id }, rse);
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error interno: {ex.Message} ");
                return BadRequest(ex.Message);
            }
        }

        [HttpPut("{id}")]
        public async Task<ActionResult> UpdateCompleteObject(string id, [FromBody] ObjectCreateDto objectUpdate)
        {
            try
            {
                if (string.IsNullOrEmpty(id))
                {
                    _logger.LogWarning($"El Id no puede estar vacio para actualizar a Api RestFulApi");
                    return BadRequest("El Id no puede estar vacio");
                }

                if (!ModelState.IsValid)
                {

                    _logger.LogWarning($"El modelo no es correcto para actualizar a Api RestFulApi");
                    return BadRequest(ModelState);
                }

                _logger.LogInformation($"Iniciar Update a Api RestFulApi");
                var rse = await _restfulApi.UpdateCompleteAsyncService(id, objectUpdate);

                if (rse == null)
                {
                    _logger.LogWarning($"No se pudo actualizar object: {id} en  Api RestFulApi");
                    return BadRequest("No se pudo actualizar object en api externa");
                }

                _logger.LogInformation($"Se actualizo correctamente el object: {id} Iniciar Update a Api RestFulApi");
                return Ok(rse);
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error interno: {ex.Message} ");
                return BadRequest(ex.Message);
            }
        }

    }
}
