using MediatR;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Tempa.Application.Commands.Animals;
using Tempa.Application.Commands.DeleteAnimalById;
using Tempa.WebAPI.Controllers;

namespace Tempa.Api.Controllers
{ 
    [ApiController]
    public class AnimalController : BaseController
    {
        private readonly IMediator _mediator;
        public AnimalController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpPost]

        public async Task<IActionResult> Create(AnimalCreateCommand command,CancellationToken cancellationToken)
        {
         var repsonse=  await  _mediator.Send(command,cancellationToken);
            return Ok(repsonse);
        }

        [HttpPost]
        public async Task<IActionResult> Delete(AnimalDeleteCommand command,CancellationToken cancellationToken)
        {
            var response=await _mediator.Send(command,cancellationToken);
            return Ok( response);
        }

    }
}
