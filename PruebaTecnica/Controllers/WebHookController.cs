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
    [Route("webhook")]
    [Produces("application/json")]
    public class WebHookController : ControllerBase
    {
        IWebHookService _webHook;
        ILogger<WebHookController> _logger;

        public WebHookController(IWebHookService webHook, ILogger<WebHookController> logger)
        {
            _webHook = webHook;
            _logger = logger;
        }


        [HttpPost]
        public async Task<ActionResult> CrearUserRandom(string id, [FromBody] UserRandomCreateDto userRandomCreate)
        {

            string header = "Surtechnology";
            string valor = "6E3F37EF-2DBC-4062-B974-5812DCB0B2AC";
            try
            {
                if (!ModelState.IsValid)
                {
                    return BadRequest(ModelState);
                }

                _logger.LogInformation("Iniciar crear UserRamdom a Api WebHook");
                var rse = await _webHook.CrearUserService(userRandomCreate, header, valor, id);

                if (rse == null)
                {
                    _logger.LogError($"Status {rse} No se pudo crear user nuevo en api externa");
                    return BadRequest("No se pudo crear nuevo user en api externa");
                }

                _logger.LogError($"Status {rse} Se crea user nuevo en api externa");
                return StatusCode(rse);
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error interno: {ex.Message}");
                return BadRequest(ex.Message);
            }
        }
    }
}
