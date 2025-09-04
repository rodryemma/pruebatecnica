using Application.DTOs;
using Application.Interfaces;
using Application.Interfaces.External;
using Infra.ExternalServices.Api;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Text.Json;

namespace PruebaTecnica.Controllers
{
    [ApiController]
    [Route("UserRandom")]
    [Produces("application/json")]
    public class RandomUserController : ControllerBase
    {
        IRandomUserService _randomUser;
        ILogger<RandomUserController> _logger;


        public RandomUserController(IRandomUserService randomUser, ILogger<RandomUserController> logger)
        {
            _randomUser = randomUser;
            _logger = logger;
        }

        [HttpGet]
        public async Task<ActionResult> GetUserRandom()
        {
            try
            {
                _logger.LogInformation($"Iniciar GetUserRandom object a Api UserRandom");

                var rse = await _randomUser.GetUserRandomService();
                if (rse == null)
                {
                    _logger.LogWarning($"No se pudo obtener el usuario en Api UserRandom");
                    return Ok(new List<UserRandomResponseDto>());
                }

                _logger.LogInformation($"Serializando Usuario en GetUserRandom");
                var ojectsExternal = JsonSerializer.Serialize<UserRandomResponseDto>(rse, new JsonSerializerOptions
                {
                    PropertyNamingPolicy = null,
                    DefaultIgnoreCondition = System.Text.Json.Serialization.JsonIgnoreCondition.WhenWritingNull,
                    WriteIndented = true
                });

                _logger.LogInformation($"Se obtuvo Usuario en GetUserRandom");
                return Content(ojectsExternal);
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error interno: {ex.Message} ");
                return BadRequest(ex.Message);
            }
        }
    }
}
