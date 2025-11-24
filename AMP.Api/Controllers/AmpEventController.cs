using AMP.Application.Events;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using System.Text.Json;

namespace AMP.Api.Controllers
{
    [ApiController]
    [Route("api/events")]
    public class AmpEventController : Controller
    {
        private readonly IMediator _mediator;

        public AmpEventController(IMediator mediator)
        {
            this._mediator = mediator;
        }

        [HttpPost]
        public async Task<IActionResult> SendJsonString([FromBody] JsonElement input)
        {
            var json = input.GetRawText();
            var result = await _mediator.Send(new CreateEventCommand(json, ""));

            return result.Match(
                value => Ok(value),
                error => Problem(detail: error.FirstOrDefault().Description.ToString(), statusCode: int.Parse(error.FirstOrDefault().Code))
            );
        }

        [HttpGet]
        public async Task<IActionResult> GetAllNodes()
        {
            var result = await _mediator.Send(new GetRecentEventsQuery(""));

            return result.Match(
                value => Ok(value),
                error => Problem(detail: error.FirstOrDefault().Description.ToString(), statusCode: int.Parse(error.FirstOrDefault().Code))
            );
        }

    }
}
