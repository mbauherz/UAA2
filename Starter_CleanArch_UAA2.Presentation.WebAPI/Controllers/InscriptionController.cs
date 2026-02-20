using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Starter_CleanArch_UAA2.ApplicationCore.Interfaces.Services;
using Starter_CleanArch_UAA2.Domain.Models;
using Starter_CleanArch_UAA2.Presentation.WebAPI.Dto.Request;


namespace Starter_CleanArch_UAA2.Presentation.WebAPI.Controllers
    {
        [Microsoft.AspNetCore.Components.Route("api/[controller]")]
        [ApiController]

        public class InscriptionController : ControllerBase
        {
            private readonly IInscriptionService _inscriptionService;

            public InscriptionController(IInscriptionService inscriptionService)
            {
                _inscriptionService = inscriptionService;
            }

            [HttpPost("abonnements")]
            [ProducesResponseType(201)]
            public IActionResult AddInscription([FromBody] RequestDto dto)
            {


            Inscription i = new Inscription(
                dto.Mail,
                dto.NewsAccept,
                dto.RecapAccept,
                dto.DayNewsAccept);


                return Created();

            }

            [HttpDelete("{Mail}")]
            [ProducesResponseType(204)]
            public IActionResult Delete([FromRoute] string Mail)
            {
                _inscriptionService.SeDesabonner(Mail);
                return NoContent();
            }

            [HttpGet("{Mail}")]
            [ProducesResponseType<Inscription>(200)]
            public IActionResult GetByMail([FromRoute] string Mail)
            {
                Inscription result = _inscriptionService.GetByMail(Mail);
                return Ok(result);
            }
        }
    }

