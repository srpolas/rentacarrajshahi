using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using RentACarRajshahi.Application.Features.Bookings.Commands;

namespace RentACarRajshahi.WebApi.Controllers;

public class BookingsController : ApiControllerBase
{
    [HttpPost]
    [ProducesResponseType(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<int>> Create(CreateBookingCommand command)
    {
        var bookingId = await Mediator.Send(command);
        return CreatedAtAction(nameof(Create), new { id = bookingId }, bookingId);
    }
}
