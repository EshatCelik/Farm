using MediatR;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Tempa.Application.Commands.Animals;

namespace Tempa.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AnimalController : ControllerBase
    {
        private readonly IMediator _mediator;
        public AnimalController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpPost]

        public async Task<ActionResult<AnimalCreateResponse>> Create(AnimalCreateCommand command)
        {
            _mediator.Send(command);
            return Ok();
        }

    }
}
