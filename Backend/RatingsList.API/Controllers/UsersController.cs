using MediatR;
using Microsoft.AspNetCore.Mvc;
using RatingsList.Application.Users.Commands.RegisterUser;
using RatingsList.Domain.Entities;
using RatingsList.Infrastructure.Persistence;
using static Microsoft.EntityFrameworkCore.DbLoggerCategory.Database;

namespace RatingsList.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class UsersController : ControllerBase
    {
        
        private readonly IMediator _mediator;

        public UsersController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpPost("register")]
        public async Task<IActionResult> CreateTestUser([FromBody] RegisterUserCommand command)
        {

            var userId = await _mediator.Send(command);

            return Ok(new { Id = userId, Message = "User registered successfully" });
        }
    }
}
